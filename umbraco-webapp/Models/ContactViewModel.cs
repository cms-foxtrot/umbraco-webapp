using umbraco_webapp.ContactForm;

namespace umbraco_webapp.Models;

public class ContactViewModel
{
    public required string FormUrl { get; init; }

    /// <summary>True after a message was saved; the page then shows a thank-you text.</summary>
    public bool Sent { get; init; }

    public ContactFormModel Form { get; init; } = new();
}
