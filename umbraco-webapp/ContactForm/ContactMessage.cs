namespace umbraco_webapp.ContactForm;

/// <summary>A message sent through the contact form (FOX-21). Stored in the <c>foxContactMessage</c> table.</summary>
public class ContactMessage
{
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 254;
    public const int MessageMaxLength = 4000;
    public const int CultureMaxLength = 10;

    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Email { get; set; }

    public required string Message { get; set; }

    /// <summary>The language of the page the message was sent from, for example "en-US" or "sv-SE".</summary>
    public required string Culture { get; set; }

    public DateTime CreatedUtc { get; set; }

    /// <summary>Creates the row to save from a validated form, without the extra spaces visitors often type.</summary>
    public static ContactMessage Create(ContactFormModel form, string culture, DateTime createdUtc) => new()
    {
        Name = (form.Name ?? string.Empty).Trim(),
        Email = (form.Email ?? string.Empty).Trim(),
        Message = (form.Message ?? string.Empty).Trim(),
        Culture = culture,
        CreatedUtc = createdUtc
    };
}
