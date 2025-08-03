using Bookmanagement.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Bookmanagement.DAL.Repository
{
    public class BookRepository
    {
        private readonly BansachContext _context;

        public BookRepository(BansachContext context)
        {
            _context = context;
        }
        public BansachContext GetContext()
        {
            return _context;
        }
        public List<Book> GetAll()
        {
            return _context.Books.Include(b => b.Category).ToList();
        }

        public Book? GetById(int id)
        {
            return _context.Books.Include(b => b.Category).FirstOrDefault(b => b.BookId == id);
        }

        public void Add(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void Update(Book book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var book = _context.Books.Find(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }

        public List<Category> GetAllCategories()
        {
            return _context.Categories.ToList();
        }
    }
}
