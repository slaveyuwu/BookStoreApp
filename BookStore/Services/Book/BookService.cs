using BookStore.Data;
using BookStore.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace BookStore.Services
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _context;

        public BookService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<BookModel> GetAllBooks() => _context.BookModels
                                                     .Include(b => b.Author)
                                                     .Include(b => b.Publisher)
                                                     .ToList();

        public BookModel GetBookById(int id)
        {
            var book = _context.BookModels.Include(b => b.Author)
                              .Include(b => b.Publisher)
                              .FirstOrDefault(b => b.Id == id);

            if (book == null) throw new KeyNotFoundException($"Book.{id} not found!");

            return book;
        }

        public void AddBook(BookModel book)
        {
            _context.BookModels.Add(book);
            _context.SaveChanges();
        }

        public void UpdateBook(BookModel book)
        {
            var existingBook = _context.BookModels.Find(book.Id);
            if (existingBook == null) return;

            existingBook.Title = book.Title;
            existingBook.AuthorId = book.AuthorId;
            existingBook.Genre = book.Genre;
            existingBook.Price = book.Price;
            existingBook.PublishDate = book.PublishDate;
            existingBook.InStock = book.InStock;

            _context.SaveChanges();
        }

        public void DeleteBook(int id)
        {
            var book = _context.BookModels.Find(id);
            if (book != null)
            {
                _context.BookModels.Remove(book);
                _context.SaveChanges();
            }
        }

        public IEnumerable<PublisherModel> GetAllPublishers() => _context.Publishers.ToList();
    }
}