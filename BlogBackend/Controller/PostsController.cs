using BlogBackend.Data;
using BlogBackend.Models;
using Microsoft.AspNetCore.Mvc;


namespace BlogBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly BlogDbContext _context;
        public PostsController(BlogDbContext context) => _context = context;

        [HttpGet]
        public IActionResult GetAll() => Ok(_context.Posts.ToList());

        [HttpPost]
        public IActionResult Create(Post post)
        {
            _context.Posts.Add(post);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetAll), post);
        }
    }
}
