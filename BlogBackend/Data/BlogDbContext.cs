using BlogBackend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

using System.Collections.Generic;

namespace BlogBackend.Data
{
    public class BlogDbContext: DbContext
    {

        public BlogDbContext(DbContextOptions<BlogDbContext> options)
            : base(options) { }

        public DbSet<Post> Posts => Set<Post>();

    }
}
