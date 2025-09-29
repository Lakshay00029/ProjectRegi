using Application.Dtos.BlogDtos;
using Application.Interfaces.Applications.Blogs;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Features.Blogs;

public class BlogApplication : IBlogApplication
{
    private readonly IBlogRepo _blogRepo;
    public BlogApplication(IBlogRepo blogRepo)
    {
        _blogRepo = blogRepo;
    }

    public async Task<BlogDto> CreateBlog(GetBlogDto input)
    {
        var blog = new Blog();
        blog.Title = input.Title;
        blog.Description = input.Description;
        blog.UpdatedDate = DateTime.Now;
        blog.CreatedDate = DateTime.Now;
        blog.EmployeeId = input.EmployeeId;
        var result = await _blogRepo.CreateBlog(blog);
        var blogDto = new BlogDto();
        blogDto.Id = result.Id;

        return blogDto;
    }

    public async Task<string> DeleteBlog(int id)
    {
        await _blogRepo.DeleteBlog(id);
        return "Deleted";
    }

    public async Task<List<BlogDto>> GetAllBlog()
    {
        var data = await _blogRepo.GetAllBlog();
        var blogs = data.Select(x => new BlogDto()
        {
            Id = x.Id,
            Title = x.Title,
            Description = x.Description,
            UpdatedDate = x.UpdatedDate,
            CreatedDate = x.CreatedDate,
        }).ToList();

        return blogs;
    }

    public async Task<BlogDto> GetById(int id)
    {
        var result = await _blogRepo.GetById(id);
        var data = new BlogDto()
        {
            Id = result.Id,
            Title = result.Title,
            Description = result.Description,
            CreatedDate = result.CreatedDate,
            UpdatedDate = result.UpdatedDate,
        };

        return data;
    }
}
