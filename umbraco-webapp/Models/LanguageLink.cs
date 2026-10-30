namespace umbraco_webapp.Models;

/// <summary>A language switcher link, e.g. "SV" pointing to the Swedish version of the current page.</summary>
public record LanguageLink(string Code, string Name, string IsoCode, string Url, bool IsCurrent);
