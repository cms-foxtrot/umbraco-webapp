using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using umbraco_webapp.ContactForm;

namespace umbraco_webapp.Tests;

public class ContactDbContextTests
{
    [Fact]
    public async Task Migrations_create_the_table_and_a_message_can_be_saved_and_read()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ContactDbContext>().UseSqlite(connection).Options;
        var sentAt = new DateTime(2026, 11, 19, 10, 30, 0, DateTimeKind.Utc);

        await using (var db = new ContactDbContext(options))
        {
            await db.Database.MigrateAsync();
            db.ContactMessages.Add(new ContactMessage
            {
                Name = "Anna",
                Email = "anna@example.com",
                Message = "Hej! När är bästa tiden att besöka Kiruna?",
                Culture = "sv-SE",
                CreatedUtc = sentAt
            });
            await db.SaveChangesAsync();
        }

        await using (var db = new ContactDbContext(options))
        {
            var saved = Assert.Single(await db.ContactMessages.ToListAsync());

            Assert.Equal("Anna", saved.Name);
            Assert.Equal("anna@example.com", saved.Email);
            Assert.Equal("Hej! När är bästa tiden att besöka Kiruna?", saved.Message);
            Assert.Equal("sv-SE", saved.Culture);
            Assert.Equal(sentAt, saved.CreatedUtc);
            Assert.Equal("foxContactMessage", db.Model.FindEntityType(typeof(ContactMessage))!.GetTableName());
        }
    }
}
