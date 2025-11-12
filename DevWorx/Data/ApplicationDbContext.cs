using DevWorx.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DevWorx.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUsers, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Services> Services { get; set; }
        public DbSet<Packages> Packages { get; set; }
    }
}
