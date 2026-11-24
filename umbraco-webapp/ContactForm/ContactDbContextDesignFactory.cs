using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace umbraco_webapp.ContactForm;

/// <summary>
/// Only used by the <c>dotnet ef</c> tool when creating migrations, so it does not have to start Umbraco.
/// The site itself gets the real connection from Umbraco (see <c>ContactFormComposer</c>).
/// </summary>
public class ContactDbContextDesignFactory : IDesignTimeDbContextFactory<ContactDbContext>
{
    public ContactDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<ContactDbContext>().UseSqlite("Data Source=contact-design.db").Options);
}
