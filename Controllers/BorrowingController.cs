using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class BorrowingController : Controller
    {
        private readonly LibraryContext _context;

        public BorrowingController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Index
        public IActionResult Index(string search)
        {
            var borrowings = _context.Borrowings
                .Include(b => b.Book)
                .Include(b => b.Reader)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                borrowings = borrowings.Where(b =>
                    b.Book.Title.Contains(search) ||
                    b.Reader.Name.Contains(search));
            }

            return View(borrowings.ToList());
        }

        // GET: Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Books = new SelectList(_context.Books, "BookId", "Title");
            ViewBag.Readers = new SelectList(_context.Readers, "ReaderId", "Name");

            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Borrowing borrowing)
        {
            ModelState.Remove("Book");
            ModelState.Remove("Reader");

            if (ModelState.IsValid)
            {
                _context.Borrowings.Add(borrowing);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Books = new SelectList(_context.Books, "BookId", "Title");
            ViewBag.Readers = new SelectList(_context.Readers, "ReaderId", "Name");

            return View(borrowing);
        }

        // GET: Edit
        public IActionResult Edit(int id)
        {
            var borrowing = _context.Borrowings.Find(id);

            if (borrowing == null)
                return NotFound();

            ViewBag.Books = new SelectList(_context.Books, "BookId", "Title", borrowing.BookId);
            ViewBag.Readers = new SelectList(_context.Readers, "ReaderId", "Name", borrowing.ReaderId);

            return View(borrowing);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Borrowing borrowing)
        {
            ModelState.Remove("Book");
            ModelState.Remove("Reader");
            if (ModelState.IsValid)
            {
                _context.Update(borrowing);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Books = new SelectList(_context.Books, "BookId", "Title", borrowing.BookId);
            ViewBag.Readers = new SelectList(_context.Readers, "ReaderId", "Name", borrowing.ReaderId);

            return View(borrowing);
        }

        // GET: Delete
        public IActionResult Delete(int id)
        {
            var borrowing = _context.Borrowings
                .Include(b => b.Book)
                .Include(b => b.Reader)
                .FirstOrDefault(b => b.BorrowingId == id);

            if (borrowing == null)
                return NotFound();

            return View(borrowing);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var borrowing = _context.Borrowings.Find(id);

            if (borrowing != null)
            {
                _context.Borrowings.Remove(borrowing);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}