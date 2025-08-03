using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bookmanagement.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookmanagement.DAL.Repository
{
    public class UserRepository
    {

        private readonly BansachContext _context;

        public UserRepository(BansachContext context)
        {
            _context = context;
        }
        public bool IsEmailDuplicate(string email, int? excludeUserId = null)
        {
            return _context.Users.Any(u => u.Email == email && (!excludeUserId.HasValue || u.UserId != excludeUserId));
        }
        public User? GetUserByUsernameAndPassword(string username, string password)
        {
            return _context.Users
                .FirstOrDefault(u => u.Username == username && u.Password == password);
        }

        public List<User> GetAllUsers()
        {
            return _context.Users.Include(u => u.Role).ToList();
        }

        public User? GetById(int id) => _context.Users.Find(id);

        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void Update(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }
    }
}
