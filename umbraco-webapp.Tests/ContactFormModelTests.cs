using System.ComponentModel.DataAnnotations;
using umbraco_webapp.ContactForm;

namespace umbraco_webapp.Tests;

public class ContactFormModelTests
{
    private static List<string> InvalidFields(ContactFormModel form)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(form, new ValidationContext(form), results, validateAllProperties: true);
        return results.SelectMany(result => result.MemberNames).ToList();
    }

    private static ContactFormModel ValidForm() => new()
    {
        Name = "Anna",
        Email = "anna@example.com",
        Message = "When is the best time to visit Kiruna?"
    };

    [Fact]
    public void A_filled_in_form_is_valid()
    {
        Assert.Empty(InvalidFields(ValidForm()));
    }

    [Fact]
    public void Fields_with_only_spaces_are_invalid()
    {
        var form = new ContactFormModel { Name = "   ", Email = " ", Message = "\n " };

        Assert.Equal(["Name", "Email", "Message"], InvalidFields(form));
    }

    [Fact]
    public void An_email_without_at_sign_is_invalid()
    {
        var form = ValidForm();
        form.Email = "anna.example.com";

        Assert.Equal(["Email"], InvalidFields(form));
    }

    [Fact]
    public void A_message_longer_than_the_database_column_is_invalid()
    {
        var form = ValidForm();
        form.Message = new string('a', ContactMessage.MessageMaxLength + 1);

        Assert.Equal(["Message"], InvalidFields(form));

        form.Message = new string('a', ContactMessage.MessageMaxLength);

        Assert.Empty(InvalidFields(form));
    }

    [Fact]
    public void Create_trims_the_fields_and_stores_language_and_time()
    {
        var sentAt = new DateTime(2026, 11, 19, 10, 30, 0, DateTimeKind.Utc);
        var form = new ContactFormModel { Name = "  Anna ", Email = " anna@example.com ", Message = "  Hej!  " };

        var message = ContactMessage.Create(form, "sv-SE", sentAt);

        Assert.Equal("Anna", message.Name);
        Assert.Equal("anna@example.com", message.Email);
        Assert.Equal("Hej!", message.Message);
        Assert.Equal("sv-SE", message.Culture);
        Assert.Equal(sentAt, message.CreatedUtc);
    }
}
