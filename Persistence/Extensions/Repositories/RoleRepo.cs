using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.DataContext;

namespace Persistence.Extensions.Repositories;

public class RoleRepo : IRoleRepo
{
    private readonly AppDbContext _context;
    public RoleRepo(AppDbContext context)
    {
        _context = context;
    }

    //public async Task<Role> CreateRole(Role role)
    //{
    //    _context.Add(role);
    //    await _context.SaveChangesAsync();
    //    return role;
    //}

    //public async Task DeleteRole(int id)
    //{
    //    var role = await _context.Roles.FindAsync(id);
    //    _context.Roles.Remove(role);
    //    await _context.SaveChangesAsync();
    //}

    //public async Task< List < Role >> GetAllRole()
    //{
    //    return await _context.Roles.ToListAsync();
    //}

    public async Task<Role> GetRoleById(int id)
    {
        return await _context.Roles.FindAsync(id);
    }

    //public async Task UpdateRole(int id, Role input)
    //{
    //    Role role = _context.Roles.Find(id);
    //    if (role != null)
    //    {
    //        role.Name = input.Name;
    //        _context.Update(role);
    //        await _context.SaveChangesAsync();
    //    }
    //}
}
