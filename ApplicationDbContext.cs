using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MyTutApp.Data
{
    // ApplicationUser, Contest, and MyDataItem must be defined in this namespace.
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Contest> Contests { get; set; }
        public DbSet<MyDataItem> MyDataItems { get; set; } // FIX: Assumes MyDataItem.cs exists
    }
}