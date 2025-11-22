namespace Harsh_demo.Data;
    using Harsh_demo.Models;

using Microsoft.EntityFrameworkCore;

public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

    public DbSet<emp> Employees { get; set; }
    }
