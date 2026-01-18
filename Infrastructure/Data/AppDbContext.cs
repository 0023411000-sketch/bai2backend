using Microsoft.EntityFrameworkCore;
using bt.Core.Entities;

namespace bt.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Class> Classes { get; set; }
    public DbSet<Student> Students { get; set; }
}