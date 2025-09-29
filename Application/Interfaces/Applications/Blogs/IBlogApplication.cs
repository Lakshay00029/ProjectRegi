using Application.Dtos.BlogDtos;

namespace Application.Interfaces.Applications.Blogs;

public interface IBlogApplication
{
    Task<BlogDto> CreateBlog(GetBlogDto blog);
    Task<BlogDto> GetById(int id);
    Task<List<BlogDto>> GetAllBlog();
    Task<string> DeleteBlog(int id);
}
