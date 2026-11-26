using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Services;
using umbraco_webapp.ContactForm;
using umbraco_webapp.Models;

namespace umbraco_webapp.Controllers;

/// <summary>
/// A simple contact form (FOX-21) that stores messages with EF Core.
/// Chery's FOX-18 form can replace the view and keep using <see cref="IContactMessageService"/>.
/// </summary>
public class ContactController : Controller
{
    private readonly ILanguageService _languageService;
    private readonly IVariationContextAccessor _variationContextAccessor;
    private readonly IContactMessageService _contactMessageService;

    public ContactController(
        ILanguageService languageService,
        IVariationContextAccessor variationContextAccessor,
        IContactMessageService contactMessageService)
    {
        _languageService = languageService;
        _variationContextAccessor = variationContextAccessor;
        _contactMessageService = contactMessageService;
    }

    // "/contact" uses the default language, "/sv/contact" Swedish.
    [HttpGet("contact")]
    [HttpGet("{lang:alpha:length(2)}/contact")]
    public async Task<IActionResult> Index(string? lang, bool sent = false)
    {
        if (await UseLanguageAsync(lang) == null)
        {
            return NotFound();
        }

        return View(new ContactViewModel { FormUrl = FormUrl(lang), Sent = sent });
    }

    [HttpPost("contact")]
    [HttpPost("{lang:alpha:length(2)}/contact")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(string? lang, [Bind(Prefix = nameof(ContactViewModel.Form))] ContactFormModel form, CancellationToken cancellationToken)
    {
        var culture = await UseLanguageAsync(lang);

        if (culture == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(new ContactViewModel { FormUrl = FormUrl(lang), Form = form });
        }

        await _contactMessageService.SaveAsync(form, culture, cancellationToken);

        // Redirect after saving, so refreshing the page does not send the message twice.
        return Redirect($"{FormUrl(lang)}?sent=true");
    }

    private static string FormUrl(string? lang) => lang == null ? "/contact" : $"/{lang.ToLowerInvariant()}/contact";

    /// <summary>Sets the page language from the URL and returns its culture, or null if the language does not exist.</summary>
    private async Task<string?> UseLanguageAsync(string? lang)
    {
        if (lang == null)
        {
            return await _languageService.GetDefaultIsoCodeAsync();
        }

        var language = (await _languageService.GetAllAsync())
            .FirstOrDefault(language => CultureInfo.GetCultureInfo(language.IsoCode).TwoLetterISOLanguageName
                .Equals(lang, StringComparison.OrdinalIgnoreCase));

        if (language == null)
        {
            return null;
        }

        _variationContextAccessor.VariationContext = new VariationContext(language.IsoCode);
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language.IsoCode);

        return language.IsoCode;
    }
}
