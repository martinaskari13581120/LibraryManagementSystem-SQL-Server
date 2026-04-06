using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models.Data;
using LibraryManagementSystem.Models;
using System.Linq;

namespace LibraryManagementSystem.Controllers
{
    public class ReaderController : Controller
    {
        private readonly LibraryContext _context;

        public ReaderController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Readers + Search
        public IActionResult Index(string search)
        {
            var readers = _context.Readers.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                readers = readers.Where(r => r.Name.Contains(search));
            }

            return View(readers.ToList());
        }

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Reader reader)
        {
            if (ModelState.IsValid)
            {
                _context.Readers.Add(reader);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(reader);
        }

        // GET: Edit
        public IActionResult Edit(int id)
        {
            var reader = _context.Readers.Find(id);
            return View(reader);
        }

        // POST: Edit
        [HttpPost]
        public IActionResult Edit(Reader reader)
        {
            _context.Readers.Update(reader);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: Delete
        public IActionResult Delete(int id)
        {
            var reader = _context.Readers.Find(id);
            return View(reader);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var reader = _context.Readers.Find(id);
            _context.Readers.Remove(reader);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}