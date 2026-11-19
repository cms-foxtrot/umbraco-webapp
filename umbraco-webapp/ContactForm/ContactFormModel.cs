using System.ComponentModel.DataAnnotations;

namespace umbraco_webapp.ContactForm;

/// <summary>
/// What a visitor fills in on the contact form. Chery's FOX-18 form can bind to this model
/// and pass it to <see cref="IContactMessageService.SaveAsync"/>.
/// The limits match the database columns, so valid input always fits.
/// </summary>
public class ContactFormModel
{
    [Required]
    [StringLength(ContactMessage.NameMaxLength)]
    public string? Name { get; set; }

    [Required]
    [EmailAddress]
    [StringLength(ContactMessage.EmailMaxLength)]
    public string? Email { get; set; }

    [Required]
    [StringLength(ContactMessage.MessageMaxLength)]
    public string? Message { get; set; }
}
