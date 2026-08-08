using ContactsManager.Data;
using ContactsManager.Models;

using Microsoft.AspNetCore.Mvc;

namespace ContactsManager.Controllers
{
    public class ContactsController : Controller
    {
        private readonly IContactRepository _repo;

        public ContactsController(IContactRepository repo)
        {
            _repo = repo;
        }
        public IActionResult Index()
        {
            var contacts = _repo.GetAll();
            return View(contacts);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Create(Contact contact)
        {
            if (ModelState.IsValid)
            {
                _repo.Add(contact);
                return RedirectToAction("Index");
            }
            else
            {
                return View(contact);
            }
        }

        // GET: Contacts/Edit/1
        public IActionResult Edit(int id)
        {
            var contact = _repo.GetById(id);
            if (contact == null)
            {
                return NotFound();
            }
            return View(contact);
        }

        // POST: Contacts/Edit/1
        [HttpPost]
        public IActionResult Edit(Contact contact)
        {
            if (ModelState.IsValid)
            {
                _repo.Update(contact);
                return RedirectToAction("Index");
            }
            return View(contact);
        }

        // GET: Contacts/Delete/1
        public IActionResult Delete(int id)
        {
            var contact = _repo.GetById(id);
            if (contact == null)
            {
                return NotFound();
            }
            return View(contact);
        }

        // POST: Contacts/Delete/1
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _repo.Delete(id);
            return RedirectToAction("Index");
        }


    }
}
