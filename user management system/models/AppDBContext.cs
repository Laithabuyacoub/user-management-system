
using Microsoft.EntityFrameworkCore;
namespace user_management_system.models;


public class AppDBContext : DbContext
{
    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }
    
    public DbSet<User> Users { get; set; }

  }


