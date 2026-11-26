namespace umbraco_webapp.Localization;

/// <summary>
/// Fixed interface text in English and Swedish. On startup these are created as Umbraco
/// dictionary items (Translation section), where editors can change them. The values here
/// are only used to create missing items and as a fallback.
/// </summary>
public static class SiteTexts
{
    public const string SwedishIsoCode = "sv-SE";

    public static readonly IReadOnlyList<(string Key, string English, string Swedish)> All =
    [
        // Layout, header and footer
        ("Site.SkipToContent", "Skip to content", "Hoppa till innehållet"),
        ("Nav.Home", "Home", "Hem"),
        ("Nav.Search", "Search", "Sök"),
        ("Nav.Contact", "Contact", "Kontakt"),
        ("Nav.ExploreDestinations", "Explore destinations ↗", "Utforska resmål ↗"),
        ("Nav.Menu", "Menu", "Meny"),
        ("Nav.Language", "Language", "Språk"),
        ("Footer.Tagline", "Your journey starts here.", "Din resa börjar här."),
        ("Footer.Destinations", "Destinations", "Resmål"),
        ("Footer.Explore", "Explore", "Utforska"),
        ("Footer.Project", "Explore Sweden — CMS Project", "Explore Sweden — CMS-projekt"),

        // Homepage
        ("Home.DefaultTitle", "Welcome to Explore Sweden", "Välkommen till Explore Sweden"),
        ("Home.DefaultIntroduction", "Discover breathtaking nature, beautiful cities and unforgettable adventures.", "Upptäck hisnande natur, vackra städer och oförglömliga äventyr."),
        ("Home.Eyebrow", "DISCOVER SCANDINAVIA", "UPPTÄCK SKANDINAVIEN"),
        ("Home.HeroButton", "Explore Destinations", "Utforska resmål"),
        ("Home.HeroImageAlt", "Beautiful scenery in Sweden", "Vacker natur i Sverige"),
        ("Home.HeroLocation", "SWEDEN • NORTHERN EUROPE", "SVERIGE • NORDEUROPA"),
        ("Home.ScrollHint", "SCROLL TO EXPLORE ↓", "SKROLLA FÖR ATT UTFORSKA ↓"),
        ("Home.IntroLabel", "WELCOME TO SWEDEN", "VÄLKOMMEN TILL SVERIGE"),
        ("Home.IntroHeading", "A country made for", "Ett land skapat för"),
        ("Home.IntroHeadingEmphasis", "discovery.", "upptäckter."),
        ("Home.IntroText", "From colorful historic streets to peaceful forests, crystal-clear lakes and the magical northern lights, Sweden offers extraordinary experiences in every season.", "Från färgglada historiska gator till fridfulla skogar, kristallklara sjöar och det magiska norrskenet erbjuder Sverige fantastiska upplevelser under alla årstider."),
        ("Home.DestinationsLabel", "PLACES TO EXPLORE", "PLATSER ATT UTFORSKA"),
        ("Home.DestinationsHeading", "Popular destinations", "Populära resmål"),
        ("Home.DestinationsNote", "Find your next adventure ↗", "Hitta ditt nästa äventyr ↗"),
        ("Home.GothenburgTitle", "Gothenburg", "Göteborg"),
        ("Home.GothenburgLabel", "COAST", "KUST"),
        ("Home.GothenburgText", "Experience charming neighborhoods, fresh seafood and the stunning Swedish west coast.", "Upplev charmiga kvarter, färska skaldjur och den fantastiska svenska västkusten."),
        ("Home.LaplandTitle", "Swedish Lapland", "Svenska Lappland"),
        ("Home.LaplandLabel", "NATURE", "NATUR"),
        ("Home.LaplandText", "Explore Arctic wilderness, breathtaking landscapes and unforgettable northern lights.", "Utforska arktisk vildmark, hisnande landskap och oförglömligt norrsken."),
        ("Home.ExperienceLabel", "THE SWEDISH EXPERIENCE", "DEN SVENSKA UPPLEVELSEN"),
        ("Home.ExperienceHeadingLine1", "Nature. Culture.", "Natur. Kultur."),
        ("Home.ExperienceHeadingLine2", "Adventure.", "Äventyr."),
        ("Home.ExperienceText", "Experience the magic of Sweden. Discover peaceful forests, vibrant cities, spectacular coastlines and unique traditions.", "Upplev Sveriges magi. Upptäck fridfulla skogar, livfulla städer, spektakulära kuster och unika traditioner."),
        ("Home.ExperienceButton", "Discover Sweden ↗", "Upptäck Sverige ↗"),

        // City and attraction pages
        ("City.Eyebrow", "CITY", "STAD"),
        ("City.About", "ABOUT THE CITY", "OM STADEN"),
        ("City.Highlights", "Highlights", "Höjdpunkter"),
        ("City.AttractionsLabel", "THINGS TO SEE", "SEVÄRDHETER"),
        ("City.AttractionsHeading", "Attractions in {0}", "Sevärdheter i {0}"),
        ("Attraction.Eyebrow", "ATTRACTION", "SEVÄRDHET"),
        ("Attraction.About", "ABOUT THE PLACE", "OM PLATSEN"),
        ("Attraction.ExploreMore", "Explore more in {0}", "Utforska mer i {0}"),
        ("Attraction.Location", "Location", "Plats"),
        ("Attraction.City", "City:", "Stad:"),
        ("Common.ReadMore", "Read more ↗", "Läs mer ↗"),

        // Search
        ("Search.PageTitle", "Search", "Sök"),
        ("Search.PageTitleWithQuery", "Search: {0}", "Sök: {0}"),
        ("Search.Description", "Search cities and attractions in Sweden.", "Sök bland städer och sevärdheter i Sverige."),
        ("Search.Eyebrow", "SEARCH", "SÖK"),
        ("Search.Heading", "Find your next destination", "Hitta ditt nästa resmål"),
        ("Search.InputLabel", "Search cities and attractions", "Sök bland städer och sevärdheter"),
        ("Search.Placeholder", "Try Stockholm, Gamla Stan or museum", "Prova Stockholm, Gamla Stan eller museum"),
        ("Search.Button", "Search", "Sök"),
        ("Search.EmptyHeading", "What would you like to explore?", "Vad vill du utforska?"),
        ("Search.EmptyText", "Search for a city, an attraction or a word such as \"historic\".", "Sök efter en stad, en sevärdhet eller ett ord som \"historisk\"."),
        ("Search.NoResultsHeading", "No results for \"{0}\"", "Inga resultat för \"{0}\""),
        ("Search.NoResultsText", "Check the spelling or try a broader word, for example a city name.", "Kontrollera stavningen eller prova ett bredare ord, till exempel ett stadsnamn."),
        ("Search.ResultCountOne", "1 result for", "1 resultat för"),
        ("Search.ResultCountMany", "{0} results for", "{0} resultat för"),
        ("Search.ViewPage", "View page ↗", "Visa sidan ↗"),

        // Contact form (FOX-21)
        ("Contact.PageTitle", "Contact us", "Kontakta oss"),
        ("Contact.Description", "Send a message to the Explore Sweden team.", "Skicka ett meddelande till Explore Sweden-teamet."),
        ("Contact.Eyebrow", "CONTACT", "KONTAKT"),
        ("Contact.Heading", "Questions about your trip?", "Frågor om din resa?"),
        ("Contact.Intro", "Send us a message and we will get back to you.", "Skicka ett meddelande så återkommer vi till dig."),
        ("Contact.Name", "Name", "Namn"),
        ("Contact.Email", "Email", "E-post"),
        ("Contact.Message", "Message", "Meddelande"),
        ("Contact.Send", "Send message", "Skicka meddelande"),
        ("Contact.NameError", "Please enter your name (max 100 characters).", "Ange ditt namn (högst 100 tecken)."),
        ("Contact.EmailError", "Please enter a valid email address.", "Ange en giltig e-postadress."),
        ("Contact.MessageError", "Please write a message (max 4000 characters).", "Skriv ett meddelande (högst 4000 tecken)."),
        ("Contact.ThankYouHeading", "Thank you for your message!", "Tack för ditt meddelande!"),
        ("Contact.ThankYouText", "We have received it and will reply as soon as we can.", "Vi har tagit emot det och svarar så snart vi kan."),
        ("Contact.SendAnother", "Send another message", "Skicka ett nytt meddelande"),

        // Weather on city pages
        ("Weather.Heading", "Weather now", "Vädret just nu"),
        ("Weather.Wind", "Wind {0:0.#} m/s", "Vind {0:0.#} m/s"),
        ("Weather.Updated", "Updated {0:HH:mm} local time", "Uppdaterat {0:HH:mm} lokal tid"),
        ("Weather.Unavailable", "Weather information is not available right now.", "Väderinformationen är inte tillgänglig just nu."),
        ("Weather.Source", "Weather data by Open-Meteo.com", "Väderdata från Open-Meteo.com"),
        ("Weather.Clear", "Clear sky", "Klart"),
        ("Weather.PartlyCloudy", "Partly cloudy", "Halvklart"),
        ("Weather.Cloudy", "Cloudy", "Mulet"),
        ("Weather.Fog", "Fog", "Dimma"),
        ("Weather.Drizzle", "Drizzle", "Duggregn"),
        ("Weather.Rain", "Rain", "Regn"),
        ("Weather.Snow", "Snow", "Snö"),
        ("Weather.Thunderstorm", "Thunderstorm", "Åska")
    ];

    private static readonly Dictionary<string, (string English, string Swedish)> ByKey =
        All.ToDictionary(text => text.Key, text => (text.English, text.Swedish));

    public static string Default(string key, string culture)
    {
        if (!ByKey.TryGetValue(key, out var text))
        {
            return key;
        }

        return culture.StartsWith("sv", StringComparison.OrdinalIgnoreCase) ? text.Swedish : text.English;
    }
}
