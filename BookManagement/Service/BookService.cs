using Bookmanagement.DAL.Models;
using Bookmanagement.DAL.Repository;
using System.Collections.Generic;

namespace BookManagement.BAL.Service
{
    public class BookService
    {
        private readonly BookRepository _bookRepo;
        private readonly BansachContext _context;
        public BookService(BookRepository repo)
        {
            _bookRepo = repo;
            _context = repo.GetContext();
        }
        public BansachContext GetContext()
        {
            return _context;
        }

        public List<Book> GetAllBooks() => _bookRepo.GetAll();
        public Book? GetBook(int id) => _bookRepo.GetById(id);
        public void AddBook(Book book) => _bookRepo.Add(book);
        public void UpdateBook(Book book) => _bookRepo.Update(book);
        public void DeleteBook(int id) => _bookRepo.Delete(id);
        public List<Category> GetCategories() => _bookRepo.GetAllCategories();
    }
}
