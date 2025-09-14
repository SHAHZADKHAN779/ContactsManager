using ContactsManager.Controllers;
using ContactsManager.Models;

namespace ContactsManager.Data
{
	public class FakeDataBaseRepository: IContactRepository
	{
		private List<Contact> MyContacts = new List<Contact>()
		{
			new Contact{Id=1, Name="Player1", Email="example111@gmail.com", Phone="03121111111", Address="City1"},
			new Contact{Id=2, Name="Player2", Email="example222@gmail.com", Phone="03122222222", Address="City2"},
			new Contact{Id=3, Name="Player3", Email="example333@gmail.com", Phone="03123333333", Address="City3"}
		};

		public List <Contact> GetAll() => MyContacts.OrderBy(Contact => Contact.Id).ToList();

		public Contact? GetById(int id) => MyContacts.FirstOrDefault(contact => contact.Id == id);

		public void Add (Contact contact)
		{
			if (MyContacts.Count==0)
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
