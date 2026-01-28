using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BudgetManagement.Data;
using BudgetManagement.Models;

namespace BudgetManagement.Controllers
{
    public class ProjectProposalsController : Controller
    {
        private readonly ApplicationDbContext _context;   // Project Proposals DB
        private readonly BudgetDbContext _budgetContext;  // Budget DB

        public ProjectProposalsController(ApplicationDbContext context, BudgetDbContext budgetContext)
        {
            _context = context;
            _budgetContext = budgetContext;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.ProjectProposals.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var projectProposal = await _context.ProjectProposals.FirstOrDefaultAsync(m => m.Id == id);
            if (projectProposal == null) return NotFound();

            return View(projectProposal);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(new[] { "IT", "Marketing", "HR", "Development", "Finance" });
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProjectName,Category,Budget")] ProjectProposal projectProposal)
        {
            if (ModelState.IsValid)
            {
                projectProposal.Status = "Pending";
                _context.Add(projectProposal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(new[] { "IT", "Marketing", "HR", "Development", "Finance" });
            return View(projectProposal);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var projectProposal = await _context.ProjectProposals.FindAsync(id);
            if (projectProposal == null) return NotFound();

            ViewBag.Categories = new SelectList(new[] { "IT", "Marketing", "HR", "Development", "Finance" }, projectProposal.Category);
            return View(projectProposal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProjectName,Category,Budget,Status")] ProjectProposal projectProposal)
        {
            if (id != projectProposal.Id) return NotFound();

            var existingProposal = await _context.ProjectProposals.FindAsync(id);
            if (existingProposal == null) return NotFound();

            // Prevent editing of Approved/Denied Proposals
            if (existingProposal.Status == "Approved" || existingProposal.Status == "Denied")
            {
                ModelState.AddModelError("", "Project Proposals that have been approved/denied can't be edited.");
                ViewBag.Categories = new SelectList(new[] { "IT", "Marketing", "HR", "Development", "Finance" }, projectProposal.Category);
                return View(existingProposal);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    existingProposal.ProjectName = projectProposal.ProjectName;
                    existingProposal.Category = projectProposal.Category;
                    existingProposal.Budget = projectProposal.Budget;
                    existingProposal.Status = projectProposal.Status;

                    if (existingProposal.Status == "Approved")
                    {
                        var categoryBudget = await _budgetContext.BudgetCategories.FirstOrDefaultAsync(c => c.Name == existingProposal.Category);

                        if (categoryBudget == null)
                        {
                            ModelState.AddModelError("", "Budget category not found. Cannot approve proposal.");
                            ViewBag.Categories = new SelectList(new[] { "IT", "Marketing", "HR", "Development", "Finance" }, projectProposal.Category);
                            return View(existingProposal);
                        }

                        if (categoryBudget.AllocatedBudget < existingProposal.Budget)
                        {
                            ModelState.AddModelError("", "Insufficient department budget. Cannot approve.");
                            ViewBag.Categories = new SelectList(new[] { "IT", "Marketing", "HR", "Development", "Finance" }, projectProposal.Category);
                            return View(existingProposal);
                        }

                        categoryBudget.AllocatedBudget -= existingProposal.Budget;
                        _budgetContext.BudgetCategories.Update(categoryBudget);
                        await _budgetContext.SaveChangesAsync();
                    }

                    _context.Update(existingProposal);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProjectProposalExists(projectProposal.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(new[] { "IT", "Marketing", "HR", "Development", "Finance" }, projectProposal.Category);
            return View(projectProposal);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var projectProposal = await _context.ProjectProposals.FirstOrDefaultAsync(m => m.Id == id);
            if (projectProposal == null) return NotFound();

            return View(projectProposal);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var projectProposal = await _context.ProjectProposals.FindAsync(id);
            if (projectProposal == null) return NotFound();

            if (projectProposal.Status == "Approved")
            {
                var categoryBudget = await _budgetContext.BudgetCategories.FirstOrDefaultAsync(c => c.Name == projectProposal.Category);
                if (categoryBudget != null)
                {
                    categoryBudget.AllocatedBudget += projectProposal.Budget;
                    _budgetContext.BudgetCategories.Update(categoryBudget);
                    await _budgetContext.SaveChangesAsync();
                }
            }

            _context.ProjectProposals.Remove(projectProposal);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProjectProposalExists(int id)
        {
            return _context.ProjectProposals.Any(e => e.Id == id);
        }
    }
}
