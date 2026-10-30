namespace umbraco_webapp.Models;

public record NavigationItem(string Title, string Url, bool IsCurrent, bool IsActive);
