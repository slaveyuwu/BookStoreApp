using BookStore.Models;
using BookStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookStore.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IAuthorManagementService _authorService;

        public BookController(IBookService bookService, IAuthorManagementService authorService)
        {
            _bookService = bookService;
            _authorService = authorService;
        }

        public IActionResult Index(string title, Genre? genre)
        {
            var books = _bookService.GetAllBooks().ToList();

            if (!string.IsNullOrWhiteSpace(title))
                books = books.Where(b => b.Title.ToLower().Contains(title.ToLower())).ToList();

            if (genre.HasValue)
                books = books.Where(b => b.Genre == genre).ToList();

            ViewBag.Authors = new SelectList(_authorService.GetAllAuthors(), "Id", "FullName");
            ViewBag.SelectedTitle = title;
            ViewBag.SelectedGenre = genre;

            return View(books);
        }

        public IActionResult Details(int id)
        {
            var book = _bookService.GetBookById(id);
            if (book == null) return NotFound();

            ViewBag.Authors = new SelectList(_authorService.GetAllAuthors(), "Id", "FullName", book.AuthorId);
            ViewBag.Publishers = new SelectList(_bookService.GetAllPublishers(), "Id", "Name", book.PublisherId);

            return View(book);
        }

        #region Create

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Authors = new SelectList(_authorService.GetAllAuthors(), "Id", "FullName");
            ViewBag.Publishers = new SelectList(_bookService.GetAllPublishers(), "Id", "Name");
            ViewBag.Genres = new SelectList(Enum.GetValues(typeof(Genre)).Cast<Genre>());
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BookModel book)
        {
            if (ModelState.IsValid)
            {
                book.Author = null;
                book.Publisher = null;

                _bookService.AddBook(book);
                return RedirectToAction("Index");
            }

            ViewBag.Authors = new SelectList(_authorService.GetAllAuthors(), "Id", "FullName", book.AuthorId);
            ViewBag.Publishers = new SelectList(_bookService.GetAllPublishers(), "Id", "Name", book.PublisherId);
            ViewBag.Genres = new SelectList(Enum.GetValues(typeof(Genre)).Cast<Genre>(), book.Genre);
            return View(book);
        }

        #endregion

        #region Edit

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var book = _bookService.GetBookById(id);
            if (book == null) return NotFound();

            ViewBag.Authors = new SelectList(_authorService.GetAllAuthors(), "Id", "FullName", book.AuthorId);
            ViewBag.Publishers = new SelectList(_bookService.GetAllPublishers(), "Id", "Name", book.PublisherId);
            ViewBag.Genres = new SelectList(Enum.GetValues(typeof(Genre)).Cast<Genre>(), book.Genre);

            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, BookModel book)
        {
            if (id != book.Id) return BadRequest();

            _bookService.UpdateBook(book);

            return RedirectToAction("Index");
        }

        #endregion

        #region Delete

        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var book = _bookService.GetBookById(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _bookService.DeleteBook(id);
            return RedirectToAction("Index");
        }

        #endregion
    }
}