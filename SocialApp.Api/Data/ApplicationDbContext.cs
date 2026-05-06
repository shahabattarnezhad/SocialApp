using Microsoft.EntityFrameworkCore;
using SocialApp.Api.Models.Auth;

namespace SocialApp.Api.Data;

public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<AppUser> AppUsers { get; set; }
}
