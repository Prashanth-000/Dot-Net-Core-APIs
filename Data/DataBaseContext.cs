using Backend_api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Backend_api.Data
{
    public class DataBaseContext : DbContext
    {
        public DataBaseContext(DbContextOptions<DataBaseContext> options) : base(options){ }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Books>().HasData(
                new Books
                {
                    id = 1,
                    Title = "The Silent Compiler",
                    Author = "Arjun Rao",
                    Desc = "A deep dive into how compilers think, fail, and quietly save developers from themselves."
                },
                new Books
                {
                    id = 2,
                    Title = "Async Await Explained Like You're Human",
                    Author = "Meera Iyer",
                    Desc = "An intuitive guide to asynchronous programming without drowning in threads and callbacks."
                },
                new Books
                {
                    id = 3,
                    Title = "REST Without Regret",
                    Author = "Daniel West",
                    Desc = "Designing APIs that age well, avoid breaking changes, and keep frontend developers sane."
                },
                new Books
                {
                    id = 4,
                    Title = "The State of State",
                    Author = "Kunal Verma",
                    Desc = "Understanding state management across modern UI frameworks with practical examples."
                },
                new Books
                {
                    id = 5,
                    Title = "Clean Code, Messy Reality",
                    Author = "Sarah Mitchell",
                    Desc = "How clean architecture survives deadlines, legacy systems, and real-world constraints."
                }
            );
        }

        public DbSet<Books> book { get; set; }
        
    }

}
