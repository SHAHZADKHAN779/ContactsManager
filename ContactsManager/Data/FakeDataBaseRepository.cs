using ContactsManager.Controllers;
using ContactsManager.Models;

namespace ContactsManager.Data
{
    public class FakeDataBaseRepository : IContactRepository
    {
        private List<Contact> MyContacts = new List<Contact>()
        {
            new Contact{Id=1, Name="Player1", Email="example123@gmail.com", Phone="03120120123", Address="City1"},
            new Contact{Id=2, Name="Player2", Email="example456@gmail.com", Phone="03124567123", Address="City2"}
        };

        public List<Contact> GetAll() => MyContacts.OrderBy(contact => contact.Id).ToList();

        public Contact? GetById(int id) => MyContacts.FirstOrDefault(contact => contact.Id == id);


        public void Add(Contact contact)
        {
            if (MyContacts.Count == 0)
            {
                contact.Id = 1;
            }
            else
            {
                contact.Id = MyContacts.Max(contact => contact.Id) + 1;
            }
            MyContacts.Add(contact);
        }

        public void Update(Contact contact)
        {
            var existing = GetById(contact.Id);

            if (existing == null)
            {
                return;
            }
            else
            {
                existing.Name = contact.Name;
                existing.Email = contact.Email;
                existing.Phone = contact.Phone;
                existing.Address = contact.Address;
            }
        }

        public void Delete(int id)
        {
            var delete = GetById(id);

            if (delete == null)
            {
                return;
            }
            else
            {
                MyContacts.Remove(delete);
            }
        }

    }
}
