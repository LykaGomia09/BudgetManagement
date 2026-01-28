using BudgetManagement.Models;
using Microsoft.EntityFrameworkCore;
namespace BudgetManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<ProjectProposal> ProjectProposals { get; set; }
        public DbSet<BudgetCategory> BudgetCategories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BudgetCategory>().HasData(
                new BudgetCategory { Id = 1, Name = "IT", AllocatedBudget = 10000 },
                new BudgetCategory { Id = 2, Name = "Marketing", AllocatedBudget = 15000 },
                new BudgetCategory { Id = 3, Name = "HR", AllocatedBudget = 8000 },
                new BudgetCategory { Id = 4, Name = "Development", AllocatedBudget = 20000 },
                new BudgetCategory { Id = 5, Name = "Finance", AllocatedBudget = 12000 }
                );

        }

    }
}
