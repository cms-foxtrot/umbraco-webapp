using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.Services;

namespace umbraco_webapp.Localization;

/// <summary>
/// Makes sure every local database has the Swedish language and the interface
/// dictionary items, so teammates get them without creating them by hand.
/// Existing items are never overwritten, so edits made in the Backoffice are kept.
/// </summary>
public class LanguageSetupHandler : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
    private readonly IRuntimeState _runtimeState;
    private readonly ILanguageService _languageService;
    private readonly IDictionaryItemService _dictionaryItemService;
    private readonly ILogger<LanguageSetupHandler> _logger;

    public LanguageSetupHandler(
        IRuntimeState runtimeState,
        ILanguageService languageService,
        IDictionaryItemService dictionaryItemService,
        ILogger<LanguageSetupHandler> logger)
    {
        _runtimeState = runtimeState;
        _languageService = languageService;
        _dictionaryItemService = dictionaryItemService;
        _logger = logger;
    }

    public async Task HandleAsync(UmbracoApplicationStartedNotification notification, CancellationToken cancellationToken)
    {
        // Skip while Umbraco is still being installed or upgraded.
        if (_runtimeState.Level != RuntimeLevel.Run)
        {
            return;
        }

        var english = await _languageService.GetDefaultLanguageAsync();
        var swedish = await EnsureSwedishAsync(english);

        if (english == null || swedish == null)
        {
            return;
        }

        foreach (var (key, englishText, swedishText) in SiteTexts.All)
        {
            if (await _dictionaryItemService.ExistsAsync(key))
            {
                continue;
            }

            var item = new DictionaryItem(key)
            {
                Translations =
                [
                    new DictionaryTranslation(english, englishText),
                    new DictionaryTranslation(swedish, swedishText)
                ]
            };

            var result = await _dictionaryItemService.CreateAsync(item, Constants.Security.SuperUserKey);

            if (!result.Success)
            {
                _logger.LogWarning("Could not create dictionary item {Key}: {Status}", key, result.Status);
            }
        }
    }

    private async Task<ILanguage?> EnsureSwedishAsync(ILanguage? english)
    {
        var swedish = await _languageService.GetAsync(SiteTexts.SwedishIsoCode);

        if (swedish != null)
        {
            return swedish;
        }

        var language = new Language(SiteTexts.SwedishIsoCode, "Swedish (Sweden)")
        {
            FallbackIsoCode = english?.IsoCode
        };

        var result = await _languageService.CreateAsync(language, Constants.Security.SuperUserKey);

        if (!result.Success)
        {
            _logger.LogWarning("Could not create the Swedish language: {Status}", result.Status);
            return null;
        }

        return result.Result;
    }
}
