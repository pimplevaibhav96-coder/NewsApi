using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsApi.Data;
using NewsApi.Models;

[Route("api/[controller]")]
[ApiController]
public class NewsController : ControllerBase
{
    private readonly AppDbContext _context;

    public NewsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<News>>> GetNews()
    {
        return await _context.News.OrderByDescending(n => n.CreatedAt).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<News>> GetNews(int id)
    {
        var news = await _context.News.FindAsync(id);
        if (news == null) return NotFound();
        return news;
    }

    [HttpPost]
    public async Task<ActionResult<News>> PostNews(News news)
    {
        news.CreatedAt = DateTime.UtcNow;
        _context.News.Add(news);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetNews), new { id = news.Id }, news);
    }
}
