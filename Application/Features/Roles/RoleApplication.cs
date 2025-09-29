using Application.Dtos.RoleDtos;
using Application.Interfaces.Applications.Roles;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Features.Roles;

public class RoleApplication : IRoleApplication
{
    private readonly IRoleRepo _roleRepo;
    public RoleApplication(IRoleRepo roleRepo)
    {
        _roleRepo = roleRepo;
    }
    //public async Task<RoleDto> CreateRole(GetRoleDto input)
    //{
    //    var role = new Role();
    //    role.Name = input.Name;
    //    //role.Id = input.Id;
    //    role.CreatedDate = DateTime.Now;
    //    var result = await _roleRepo.CreateRole(role);
    //    var roleDto = new RoleDto();
    //    roleDto.Id = result.Id;
    //    return roleDto;
    //}
    //public async Task<string> DeleteRole(int id)
    //{
    //    await _roleRepo.DeleteRole(id);
    //    return "Deleted";
    //}
    //public async Task<List<RoleDto>> GetAllRole()
    //{
    //    var data = await _roleRepo.GetAllle();
    //    var roles = data.Select(x => new RoleDto()
    //    {
    //        Id = x.Id,
    //        Name = x.Name,
    //        CreatedDate = x.CreatedDate,
    //        UpdatedDate = x.UpdatedDate,
    //    }).ToList();

    //    return roles;
    //}

    public async Task<RoleDto> GetRoleById(int id)
    {
        var res = await _roleRepo.GetRoleById(id);
        var role = new RoleDto()
        {
            Id = res.Id,
            Name = res.Name,
            CreatedDate = res.CreatedDate,
            UpdatedDate = res.UpdatedDate,
        };
        return role;
    }

    //    public async Task<string> UpdateRole(int id, GetRoleDto input)
    //    {
    //        var role = await _roleRepo.GetRoleById(id);
    //        if (role == null)
    //        {
    //            throw new Exception("Not Found");
    //        }
    //        role.Name = input.Name;
    //        await _roleRepo.UpdateRole(id, role);
    //        return "Profile Update";
    //    }
}
