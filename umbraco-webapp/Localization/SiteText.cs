using System.Globalization;
using Umbraco.Cms.Core.Dictionary;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace umbraco_webapp.Localization;

/// <summary>
/// Reads interface text from the Umbraco dictionary in the language of the current page.
/// Views use it as <c>@Text["Nav.Home"]</c>; see <see cref="SiteTexts"/> for the keys.
/// </summary>
public class SiteText
{
    private readonly ICultureDictionaryFactory _dictionaryFactory;
    private readonly IVariationContextAccessor _variationContextAccessor;

    public SiteText(ICultureDictionaryFactory dictionaryFactory, IVariationContextAccessor variationContextAccessor)
    {
        _dictionaryFactory = dictionaryFactory;
        _variationContextAccessor = variationContextAccessor;
    }

    /// <summary>The culture of the current page, e.g. "en-US" or "sv-SE".</summary>
    public string Culture
    {
        get
        {
            var culture = _variationContextAccessor.VariationContext?.Culture;
            return string.IsNullOrEmpty(culture) ? CultureInfo.CurrentUICulture.Name : culture;
        }
    }

    /// <summary>The two-letter language code for the html lang attribute, e.g. "en" or "sv".</summary>
    public string Language => CultureInfo.GetCultureInfo(Culture).TwoLetterISOLanguageName;

    public string this[string key]
    {
        get
        {
            var value = _dictionaryFactory.CreateDictionary(CultureInfo.GetCultureInfo(Culture))[key];
            return string.IsNullOrWhiteSpace(value) ? SiteTexts.Default(key, Culture) : value;
        }
    }

    public string Format(string key, params object?[] args) =>
        string.Format(CultureInfo.GetCultureInfo(Culture), this[key], args);
}
