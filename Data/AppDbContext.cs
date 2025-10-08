using investify.Models;
using Microsoft.EntityFrameworkCore;

namespace investify.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    
    DbSet<User> Users { get; set; }
    DbSet<Startup> Ideas { get; set; }
    DbSet<Proposal> Proposals { get; set; }
}