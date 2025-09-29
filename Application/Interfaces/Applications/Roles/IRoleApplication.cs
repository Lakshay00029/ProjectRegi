using Application.Dtos.RoleDtos;

namespace Application.Interfaces.Applications.Roles;

public interface IRoleApplication
{
    //Task<RoleDto> CreateRole(GetRoleDto input);
    Task<RoleDto> GetRoleById(int id);
    //Task<List<RoleDto>> GetAllRole();
    //Task<string> UpdateRole(int id, GetRoleDto input);
    //Task<string> DeleteRole(int id);
}
