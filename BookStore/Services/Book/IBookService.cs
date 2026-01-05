using BookStore.Models;
using System.Collections.Generic;

namespace BookStore.Services
{
    public interface IBookService
    {
        IEnumerable<BookModel> GetAllBooks();
        BookModel GetBookById(int id);
        void AddBook(BookModel book);
        void UpdateBook(BookModel book);
        void DeleteBook(int id);
        IEnumerable<PublisherModel> GetAllPublishers();
    }
}