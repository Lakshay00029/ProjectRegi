using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IRoleRepo
{
    //Task<List<Role>> GetAllRole();
    Task<Role> GetRoleById(int id);
    //Task<Role> CreateRole(Role role);
    //Task UpdateRole(int id, Role role);
    //Task DeleteRole(int id);
}
