using Microsoft.EntityFrameworkCore;
using NewsApi.Models;
using System.Collections.Generic;

namespace NewsApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<News> News { get; set; }
    }
}
