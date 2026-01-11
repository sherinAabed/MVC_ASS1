using Microsoft.EntityFrameworkCore;
using MVC_ASS1.Models;

namespace MVC_ASS1.Data
{

     class ApplicationDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder
                .UseSqlServer("Server=.;Database=Ass2MVC;TrustServerCertificate=True;Trusted_Connection=True");
        }
    }

}
