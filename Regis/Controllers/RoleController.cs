using Application.Dtos.RoleDtos;
using Application.Interfaces.Applications.Roles;
using Microsoft.AspNetCore.Mvc;

namespace Regis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleApplication _role;
        public RoleController(IRoleApplication role)
        {
            _role = role;
        }
        //[HttpPost]
        //public async Task<int> Post(GetRoleDto input)
        //{
        //    var data = await _role.CreateRole(input);
        //    return data.Id;
        //}

        //[HttpGet]
        //public async Task<List<RoleDto>> GetAll()
        //{
        //    return await _role.GetAllRole();
        //}
        [HttpGet("{id}")]
        public async Task<RoleDto> Get(int id)
        {
            return await _role.GetRoleById(id);
        }
        //[HttpPut("{id}")]
        //public async Task<string> Put(int id, GetRoleDto input)
        //{
        //    return await _role.UpdateRole(id,input);
        //}

        //[HttpDelete("{id}")]
        //public async Task<string> Delete(int id)
        //{
        //    return await _role.DeleteRole(id);
        //}
    }
}
