using LearnFlow_AspMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace LearnFlow_AspMVC.Data
{




    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
            
        }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Tools> Tools { get; set; }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Tip> Tips { get; set; }

    }



}
