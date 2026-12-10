using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using _88242020346_TranHuuThien.Models;

namespace _88242020346_TranHuuThien.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{

public DbSet<_88242020346_TranHuuThien.Models.Movie> Movie { get; set; }
}
