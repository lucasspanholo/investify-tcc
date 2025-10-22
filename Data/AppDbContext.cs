using investify.Models;
using Microsoft.EntityFrameworkCore;

namespace investify.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Startup> Ideas { get; set; }
    public DbSet<Proposal> Proposals { get; set; }
}