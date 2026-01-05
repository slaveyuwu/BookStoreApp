using BookStore.Models;

namespace BookStore.Services
{
    public interface IAuthorManagementService
    {
        IEnumerable<AuthorModel> GetAllAuthors();
        AuthorModel GetAuthorById(int id);
        void AddAuthor(AuthorModel author);
        void UpdateAuthor(AuthorModel author, List<int> selectedBookIds);
        void DeleteAuthor(int id);
        void UpdateBook(BookModel book);
        IEnumerable<BookModel> GetAllBooks();
    }
}