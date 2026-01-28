using Microsoft.AspNetCore.Mvc;
using BudgetManagement.Data;
using BudgetManagement.Models;
using System.Linq;
using BudgetManagement.ViewModels;

namespace BudgetManagement.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var viewModel = new AdminDashboardViewModel
            {
                Proposals = _context.ProjectProposals.ToList(),
                BudgetCategories = _context.BudgetCategories.ToList()
            };
            return View(viewModel);
        }

        public IActionResult Approve(int id)
        {
            var proposal = _context.ProjectProposals.Find(id);
            if (proposal != null)
            {
                var categoryBudget = _context.BudgetCategories.FirstOrDefault(c => c.Name == proposal.Category);
                if (categoryBudget != null && categoryBudget.AllocatedBudget >= proposal.Budget)
                {
                    proposal.Status = "Approved";
                    categoryBudget.AllocatedBudget -= proposal.Budget;
                    _context.SaveChanges();
                }
            }
            return RedirectToAction("Index");
        }

        public IActionResult Deny(int id)
        {
            var proposal = _context.ProjectProposals.Find(id);
            if (proposal != null)
            {
                //Refund budget if changing from Approved to Denied
                if (proposal.Status == "Approved")
                {
                    var categoryBudget = _context.BudgetCategories.FirstOrDefault(c => c.Name == proposal.Category);
                    if (categoryBudget != null)
                    {
                        categoryBudget.AllocatedBudget += proposal.Budget;
                    }
                }

                proposal.Status = "Denied";
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult SetBudget()
        {
            return View(_context.BudgetCategories.ToList());
        }

        [HttpPost]
        public IActionResult SetBudget(BudgetCategory category)
        {
            var existingCategory = _context.BudgetCategories.Find(category.Id);
            if (existingCategory != null)
            {
                existingCategory.AllocatedBudget = category.AllocatedBudget;
                _context.SaveChanges();
            }
            return RedirectToAction("SetBudget");
        }

        // Edit Approval Status Only
        public IActionResult Edit(int id)
        {
            var proposal = _context.ProjectProposals.Find(id);
            if (proposal == null)
            {
                return NotFound();
            }
            return View(proposal);
        }

        [HttpPost]
        public IActionResult Edit(int id, string status)
        {
            var existingProposal = _context.ProjectProposals.Find(id);
            if (existingProposal == null)
            {
                return NotFound();
            }

            var categoryBudget = _context.BudgetCategories.FirstOrDefault(c => c.Name == existingProposal.Category);

            if (status == "Approved" && (categoryBudget == null || categoryBudget.AllocatedBudget < existingProposal.Budget))
            {
                ModelState.AddModelError("Status", "Insufficient budget for approval.");
                return View(existingProposal);
            }

            //Refund budget if changing from Approved to Denied
            if (existingProposal.Status == "Approved" && status == "Denied" && categoryBudget != null)
            {
                categoryBudget.AllocatedBudget += existingProposal.Budget;
            }
            //Deduct budget if changing from Pending/Denied to Approved
            else if (existingProposal.Status != "Approved" && status == "Approved" && categoryBudget != null)
            {
                categoryBudget.AllocatedBudget -= existingProposal.Budget;
            }

            existingProposal.Status = status;
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Details action
        public IActionResult Details(int id)
        {
            var proposal = _context.ProjectProposals.Find(id);
            if (proposal == null)
            {
                return NotFound();
            }
            return View(proposal);
        }
    }
}