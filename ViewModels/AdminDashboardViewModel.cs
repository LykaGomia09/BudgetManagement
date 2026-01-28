using BudgetManagement.Models;
using System.Collections.Generic;

namespace BudgetManagement.ViewModels
{
    public class AdminDashboardViewModel
    {
        public IEnumerable<ProjectProposal> Proposals { get; set; }
        public IEnumerable<BudgetCategory> BudgetCategories { get; set; }
    }
}