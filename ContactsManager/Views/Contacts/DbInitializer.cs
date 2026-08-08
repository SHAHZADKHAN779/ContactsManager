using ContactsManager.Data;
using ContactsManager.Models;

namespace ContactsManager.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            // Agar table me already data hai to kuch mat karo
            if (context.Contacts.Any())
                return;

            var contacts = new List<Contact>
            {
                new Contact { Name = "Ali Khan", Email = "ali@example.com", Phone = "03001234567", Address = "Karachi" },
                new Contact { Name = "Sara Ahmed", Email = "sara@example.com", Phone = "03111234567", Address = "Lahore" },
                new Contact { Name = "Bilal Shah", Email = "bilal@example.com", Phone = "03221234567", Address = "Islamabad" }
            };

            context.Contacts.AddRange(contacts);
            context.SaveChanges();
        }
    }
}
