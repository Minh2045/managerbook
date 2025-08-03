using Bookmanagement.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace Bookmanagement.DAL.Repository
{
    public class RoleRepository
    {
        private readonly BansachContext _context;

        public RoleRepository(BansachContext context)
        {
            _context = context;
        }

        public List<Role> GetAllRoles()
        {
            return _context.Roles.ToList();
        }

        public Role GetRoleById(int id)
        {
            return _context.Roles.FirstOrDefault(r => r.RoleId == id);
        }
    }
}
