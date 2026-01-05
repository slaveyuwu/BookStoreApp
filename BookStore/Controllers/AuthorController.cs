using BookStore.Models;
using BookStore.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BookStore.Controllers
{
    public class AuthorController : Controller
    {
        private readonly IAuthorManagementService _authorService;

        public AuthorController(IAuthorManagementService authorService)
        {
            _authorService = authorService;
        }

        public IActionResult Index(string name, string nationality)
        {
            var authors = _authorService.GetAllAuthors().ToList();

            if (!string.IsNullOrWhiteSpace(name))
                authors = authors.Where(a => a.FullName.ToLower().Contains(name.ToLower())).ToList();

            if (!string.IsNullOrWhiteSpace(nationality))
                authors = authors.Where(a => a.Nationality.ToLower().Contains(nationality.ToLower())).ToList();

            ViewBag.SelectedName = name;
            ViewBag.SelectedNationality = nationality;

            return View(authors);
        }

        public IActionResult Details(int id)
        {
            var author = _authorService.GetAuthorById(id);
            if (author == null) return NotFound();
            return View(author);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AuthorModel author)
        {
            if (ModelState.IsValid)
            {
                _authorService.AddAuthor(author);
                return RedirectToAction(nameof(Index));
            }
            return View(author);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var author = _authorService.GetAuthorById(id);
            if (author == null) return NotFound();

            ViewBag.Books = _authorService.GetAllBooks();
            return View(author);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, AuthorModel author, List<int> selectedBookIds)
        {
            if (id != author.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _authorService.UpdateAuthor(author, selectedBookIds);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Books = _authorService.GetAllBooks();
            return View(author);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var author = _authorService.GetAuthorById(id);
            if (author == null) return NotFound();
            return View(author);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _authorService.DeleteAuthor(id);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult AssignBook(int id)
        {
            var author = _authorService.GetAuthorById(id);
            if (author == null) return NotFound();

            ViewBag.AuthorId = id;
            ViewBag.Books = _authorService.GetAllBooks().Where(b => b.AuthorId != id).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AssignBook(int authorId, int bookId)
        {
            var author = _authorService.GetAuthorById(authorId);
            var book = _authorService.GetAllBooks().FirstOrDefault(b => b.Id == bookId);

            if (author == null || book == null) return NotFound();

            book.AuthorId = authorId;
            _authorService.UpdateBook(book);

            return RedirectToAction("Details", new { id = authorId });
        }

        public IActionResult AuthorBooks(int id)
        {
            var author = _authorService.GetAuthorById(id);
            if (author == null) return NotFound();

            var books = author.Books.ToList();
            ViewBag.AuthorName = author.FullName;
            return View(books);
        }
    }
}