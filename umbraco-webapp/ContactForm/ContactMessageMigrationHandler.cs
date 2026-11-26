using Microsoft.EntityFrameworkCore;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.Services;

namespace umbraco_webapp.ContactForm;

/// <summary>
/// Runs the contact form's EF Core migrations when the site starts, so every local database
/// gets the foxContactMessage table without manual steps. Does nothing when it is up to date.
/// </summary>
public class ContactMessageMigrationHandler : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
    private readonly IRuntimeState _runtimeState;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<ContactMessageMigrationHandler> _logger;

    public ContactMessageMigrationHandler(
        IRuntimeState runtimeState,
        IServiceScopeFactory serviceScopeFactory,
        ILogger<ContactMessageMigrationHandler> logger)
    {
        _runtimeState = runtimeState;
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    public async Task HandleAsync(UmbracoApplicationStartedNotification notification, CancellationToken cancellationToken)
    {
        // Skip while Umbraco is still being installed or upgraded.
        if (_runtimeState.Level != RuntimeLevel.Run)
        {
            return;
        }

        // The DbContext is a scoped service, so it needs its own service scope here.
        using var serviceScope = _serviceScopeFactory.CreateScope();
        var db = serviceScope.ServiceProvider.GetRequiredService<ContactDbContext>();

        var pending = (await db.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();

        if (pending.Count == 0)
        {
            return;
        }

        await db.Database.MigrateAsync(cancellationToken);
        _logger.LogInformation("Contact form: applied database migrations {Migrations}", pending);
    }
}
