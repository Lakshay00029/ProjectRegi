using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBlogRepo
{
    Task<Blog> CreateBlog(Blog blog);
    Task<Blog> GetById(int id);
    Task<List<Blog>> GetAllBlog();
    Task DeleteBlog(int id);
}
