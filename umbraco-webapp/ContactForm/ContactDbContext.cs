using Microsoft.EntityFrameworkCore;

namespace umbraco_webapp.ContactForm;

/// <summary>
/// EF Core context for the contact form messages. It is registered with Umbraco's
/// <c>AddUmbracoDbContext</c>, so it uses the same database (and transactions) as Umbraco.
/// </summary>
public class ContactDbContext : DbContext
{
    public ContactDbContext(DbContextOptions<ContactDbContext> options)
        : base(options)
    {
    }

    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ContactMessage>(message =>
        {
            message.ToTable("foxContactMessage");
            message.HasKey(x => x.Id);
            message.Property(x => x.Name).IsRequired().HasMaxLength(ContactMessage.NameMaxLength);
            message.Property(x => x.Email).IsRequired().HasMaxLength(ContactMessage.EmailMaxLength);
            message.Property(x => x.Message).IsRequired().HasMaxLength(ContactMessage.MessageMaxLength);
            message.Property(x => x.Culture).IsRequired().HasMaxLength(ContactMessage.CultureMaxLength);
            message.Property(x => x.CreatedUtc).IsRequired();
        });
    }
}
