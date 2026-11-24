using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Extensions;

namespace umbraco_webapp.ContactForm;

public class ContactFormComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        // Same database as Umbraco (SQLite for the team), with Umbraco's scopes and transactions.
        builder.Services.AddUmbracoDbContext<ContactDbContext>(
            (serviceProvider, options, connectionString, providerName) => options.UseUmbracoDatabaseProvider(serviceProvider),
            shareUmbracoConnection: true);

        builder.Services.AddScoped<IContactMessageService, ContactMessageService>();

        builder.AddNotificationAsyncHandler<UmbracoApplicationStartedNotification, ContactMessageMigrationHandler>();
    }
}
