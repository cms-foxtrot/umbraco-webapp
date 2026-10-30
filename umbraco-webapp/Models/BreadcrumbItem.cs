namespace umbraco_webapp.Models;

/// <summary>A breadcrumb step. The current page has no <see cref="Url"/>.</summary>
public record BreadcrumbItem(string Title, string? Url = null);
