using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Notifications;

namespace umbraco_webapp.Localization;

public class LocalizationComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.AddScoped<SiteText>();
        builder.AddNotificationAsyncHandler<UmbracoApplicationStartedNotification, LanguageSetupHandler>();
    }
}
