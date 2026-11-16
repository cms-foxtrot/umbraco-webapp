using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Infrastructure.BackgroundJobs;

namespace umbraco_webapp.Weather;

public class WeatherComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.AddMemoryCache();

        builder.Services.AddHttpClient(WeatherService.HttpClientName, client =>
        {
            client.BaseAddress = new Uri("https://api.open-meteo.com/");
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        builder.Services.AddSingleton<IWeatherService, WeatherService>();

        builder.Services.AddSingleton<IDistributedBackgroundJob, WeatherRefreshJob>();

        builder.AddNotificationAsyncHandler<UmbracoApplicationStartedNotification, CoordinatePickerSetupHandler>();
    }
}
