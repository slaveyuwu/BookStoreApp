using BookStore.Data;
using BookStore.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Services
{
    public class AuthorManagementService : IAuthorManagementService
    {
        private readonly ApplicationDbContext _context;

        public AuthorManagementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<AuthorModel> GetAllAuthors()
        {
            return _context.Authors.Include(a => a.Books).AsNoTracking().ToList();
        }

        public AuthorModel GetAuthorById(int id)
        {
            return _context.Authors.Include(a => a.Books).FirstOrDefault(a => a.Id == id);
        }

        public void AddAuthor(AuthorModel author)
        {
            _context.Authors.Add(author);
            _context.SaveChanges();
        }

        public void UpdateBook(BookModel book)
        {
            _context.BookModels.Update(book);
            _context.SaveChanges();
        }

        public void UpdateAuthor(AuthorModel author, List<int> selectedBookIds)
        {
            var existingAuthor = _context.Authors.Include(a => a.Books).FirstOrDefault(a => a.Id == author.Id);
            if (existingAuthor == null) return;

            existingAuthor.FullName = author.FullName;
            existingAuthor.BirthDate = author.BirthDate;
            existingAuthor.Nationality = author.Nationality;
            existingAuthor.Email = author.Email;
            existingAuthor.Website = author.Website;
            existingAuthor.IsActive = author.IsActive;

            existingAuthor.Books.Clear();
            if (selectedBookIds != null)
            {
                var books = _context.BookModels.Where(b => selectedBookIds.Contains(b.Id)).ToList();
                foreach (var book in books) existingAuthor.Books.Add(book);
            }

            _context.SaveChanges();
        }

        public void DeleteAuthor(int id)
        {
            var author = _context.Authors.Find(id);
            if (author != null)
            {
                _context.Authors.Remove(author);
                _context.SaveChanges();
            }
        }

        public IEnumerable<BookModel> GetAllBooks()
        {
            return _context.BookModels.AsNoTracking().ToList();
        }
    }
}