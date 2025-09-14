using ContactsManager.Data;
using ContactsManager.Models;
using Microsoft.AspNetCore.Mvc;

namespace ContactsManager.Controllers
{
	public class ContactsController : Controller
	{
		private readonly AppDbContext _context;

		public ContactsController(AppDbContext context)
		{
			_context = context;
		}
		/*
		public IActionResult Index(string search)
		{
			var contacts = _repo.GetAll();

			if (!string.IsNullOrEmpty(search))
			{
				contacts = contacts.Where(contact => contact.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
				|| contact.Email.Contains(search, StringComparison.OrdinalIgnoreCase))
				.ToList();
			}
			return View(contacts);
		}
		*/

		public IActionResult Index(string search, string sortOrder)
		{
			//ViewBag.NameSort = String.IsNullOrEmpty(sortOrder) ? "descendingName" : "ascendingName";

			ViewBag.NameSort = sortOrder == "ascending" ? "descending" : "ascending";

			var contacts = _context.Contacts.ToList();

			if (!string.IsNullOrEmpty(search))
			{
				contacts = contacts.Where(contact => contact.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
				|| contact.Email.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
			}

			switch (sortOrder)
			{
				case "descending":
					contacts = contacts.OrderByDescending(c => c.Name).ToList();
					break;
				case "ascending":
					contacts = contacts.OrderBy(c => c.Name).ToList();
					break;
			}

			return View(contacts);
		}

		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Create (Contact contact)
		{
			if (ModelState.IsValid)
			{
				_context.Contacts.Add(contact);
				_context.SaveChanges();
				return RedirectToAction(nameof(Index));
			}
			else
			{
				return View(contact);
			}
		}

		[HttpGet]
		public IActionResult Edit(int id)
		{
			var edit = _context.Contacts.Find(id);
			
			if (edit == null)
			{
				return NotFound();
			}
			else
			{
				return View(edit);
			}
		}

		[HttpPost]
		public IActionResult Edit(Contact contact)
		{
			if (ModelState.IsValid)
			{
				_context.Contacts.Update(contact);
				_context.SaveChanges();
				return RedirectToAction(nameof(Index));
			}
			else
			{
				return View(contact);
			}
		}

		public IActionResult Delete(int id)
		{
			var delete = _context.Contacts.Find(id);

			if (delete == null)
			{
				return NotFound();
			}
			else
			{
				return View(delete);
			}

		}
			[HttpPost, ActionName("Delete")]

		public IActionResult DeleteConfirmed (int id)
		{
			var delete = _context.Contacts.Find(id);
			if (delete == null)
			{
				return NotFound();
			}
			else
			{
				_context.Contacts.Remove(delete);
				_context.SaveChanges();
				return RedirectToAction(nameof(Index));
			}	
		}

		public IActionResult Details(int id)
		{
			var details = _context.Contacts.Find(id);
			if (details == null)
			{
				return NotFound();
			}
			else
			{
				return View(details);
			}
		}

		}
	}

