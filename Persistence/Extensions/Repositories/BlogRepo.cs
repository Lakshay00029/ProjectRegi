using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.DataContext;

namespace Persistence.Extensions.Repositories;

public class BlogRepo : IBlogRepo
{
    private readonly AppDbContext _context;
    public BlogRepo(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Blog> CreateBlog(Blog blog)
    {
        _context.Blogs.Add(blog);
        await _context.SaveChangesAsync();
        return blog;
    }

    public async Task DeleteBlog(int id)
    {
        var blog = await _context.Blogs.FindAsync(id);
        _context.Blogs.Remove(blog);
    }

    public async Task<List<Blog>> GetAllBlog()
    {
        return await _context.Blogs.ToListAsync();
    }

    public async Task<Blog> GetById(int id)
    {
        return await _context.Blogs.FindAsync(id);
    }
}
