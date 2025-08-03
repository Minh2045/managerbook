using Bookmanagement.DAL.Models;
using Bookmanagement.DAL.Repository;
using System.Collections.Generic;

namespace BookManagement.BAL.Service
{
    public class RoleService
    {
        private readonly RoleRepository _roleRepository;

        public RoleService(RoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public List<Role> GetAllRoles()
        {
            return _roleRepository.GetAllRoles();
        }

        public Role GetRoleById(int id)
        {
            return _roleRepository.GetRoleById(id);
        }
    }
}
