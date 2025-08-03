using Bookmanagement.DAL.Repository;
using Bookmanagement.DAL.Models;

namespace BookManagement.BAL.Service
{
    public class UserService
    {
        private readonly UserRepository _userRepo;

        public UserService(UserRepository repo)
        {
            _userRepo = repo;
        }

 
        public User? Login(string username, string password)
        {
            return _userRepo.GetUserByUsernameAndPassword(username, password);
        }
        public bool IsEmailDuplicate(string email, int? excludeUserId = null)
        {
            return _userRepo.IsEmailDuplicate(email, excludeUserId);
        }
        public List<User> GetAllUsers() => _userRepo.GetAllUsers();
        public User? GetUser(int id) => _userRepo.GetById(id);
        public void AddUser(User user) => _userRepo.Add(user);
        public void UpdateUser(User user) => _userRepo.Update(user);
        public void DeleteUser(int id) => _userRepo.Delete(id);
    }
}