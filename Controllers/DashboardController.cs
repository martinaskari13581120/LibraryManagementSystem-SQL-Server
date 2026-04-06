using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models.Data;
using System.Linq;

namespace LibraryManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly LibraryContext _context;

        public DashboardController(LibraryContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var totalBooks = _context.Books.Count();
            var totalReaders = _context.Readers.Count();
            var totalBorrowings = _context.Borrowings.Count();

            var activeBorrowings = _context.Borrowings
                .Where(b => b.ReturnDate == null)
                .Count();

            var model = new
            {
                TotalBooks = totalBooks,
                TotalReaders = totalReaders,
                TotalBorrowings = totalBorrowings,
                ActiveBorrowings = activeBorrowings
            };

            return View(model);
        }
    }
}