using System.ComponentModel.DataAnnotations;
namespace BudgetManagement.Models

{
    public class ProjectProposal
    {
        public int Id { get; set; }
        public string ProjectName { get; set; }
        public string Category { get; set; }
        public decimal Budget { get; set; }
        public string Status { get; set; } = "Pending";
    }
}
