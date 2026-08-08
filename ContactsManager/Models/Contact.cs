using System.ComponentModel.DataAnnotations;
using ContactsManager.Controllers;
using ContactsManager.Data;

namespace ContactsManager.Models
{
    public class ContactA
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }

        public string Address { get; set; }

    }
}
