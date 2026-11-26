using Umbraco.Cms.Persistence.EFCore.Scoping;

namespace umbraco_webapp.ContactForm;

public interface IContactMessageService
{
    /// <summary>Saves a validated contact form in the database and returns the stored message.</summary>
    Task<ContactMessage> SaveAsync(ContactFormModel form, string culture, CancellationToken cancellationToken = default);
}

/// <summary>Stores contact form messages with EF Core inside an Umbraco scope.</summary>
public class ContactMessageService : IContactMessageService
{
    private readonly IEFCoreScopeProvider<ContactDbContext> _scopeProvider;

    public ContactMessageService(IEFCoreScopeProvider<ContactDbContext> scopeProvider)
    {
        _scopeProvider = scopeProvider;
    }

    public async Task<ContactMessage> SaveAsync(ContactFormModel form, string culture, CancellationToken cancellationToken = default)
    {
        var message = ContactMessage.Create(form, culture, DateTime.UtcNow);

        using var scope = _scopeProvider.CreateScope();

        await scope.ExecuteWithContextAsync<Task>(async db =>
        {
            db.ContactMessages.Add(message);
            await db.SaveChangesAsync(cancellationToken);
        });

        scope.Complete();

        return message;
    }
}
