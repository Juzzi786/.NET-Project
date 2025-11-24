using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Personal_Expense_Tracker.Data;
using Personal_Expense_Tracker.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Personal_Expense_Tracker.Controllers
{
    [Authorize]
    public class TransactionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public TransactionsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Helper method to get the current user's ID
        private string GetCurrentUserId()
        {
            return _userManager.GetUserId(User)!; // '!' fixes the nullable warning
        }

        // GET: Transactions
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var applicationDbContext = _context.Transactions
                .Include(t => t.Category) // This "joins" the Category table to show the name
                .Where(t => t.UserId == userId) // Filter by the logged-in user
                .OrderByDescending(t => t.Date); // Show newest first

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Transactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var userId = GetCurrentUserId();

            var transaction = await _context.Transactions
                .Include(t => t.Category)
                .FirstOrDefaultAsync(m => m.TransactionId == id && m.UserId == userId);

            if (transaction == null) return NotFound();

            return View(transaction);
        }

        // GET: Transactions/Create
        public IActionResult Create()
        {
            var userId = GetCurrentUserId();
            // This is the crucial line to load the categories for the dropdown
            ViewData["CategoryId"] = new SelectList(_context.Categories.Where(c => c.UserId == userId), "CategoryId", "Name");
            return View();
        }

        // POST: Transactions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TransactionId,Description,Amount,Date,TransactionType,CategoryId")] Transaction transaction)
        {
            var userId = GetCurrentUserId();
            transaction.UserId = userId; // Set the user ID on the new transaction

            ModelState.Remove("UserId"); // Remove from validation, we set it manually

            if (ModelState.IsValid)
            {
                _context.Add(transaction);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // If the save fails, we must reload the dropdown list
            ViewData["CategoryId"] = new SelectList(_context.Categories.Where(c => c.UserId == userId), "CategoryId", "Name", transaction.CategoryId);
            return View(transaction);
        }

        // GET: Transactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var userId = GetCurrentUserId();

            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.TransactionId == id && t.UserId == userId);

            if (transaction == null) return NotFound();

            // Load the dropdown for the edit page
            ViewData["CategoryId"] = new SelectList(_context.Categories.Where(c => c.UserId == userId), "CategoryId", "Name", transaction.CategoryId);
            return View(transaction);
        }

        // POST: Transactions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TransactionId,Description,Amount,Date,TransactionType,CategoryId")] Transaction transaction)
        {
            if (id != transaction.TransactionId) return NotFound();
            var userId = GetCurrentUserId();
            transaction.UserId = userId; // Ensure user ID is set correctly

            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                try
                {
                    // Verify the user owns this transaction before updating
                    var originalTransaction = await _context.Transactions
                        .AsNoTracking()
                        .FirstOrDefaultAsync(t => t.TransactionId == id && t.UserId == userId);

                    if (originalTransaction == null) return NotFound(); // User doesn't own this

                    _context.Update(transaction);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TransactionExists(transaction.TransactionId, userId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            // If save fails, reload the dropdown
            ViewData["CategoryId"] = new SelectList(_context.Categories.Where(c => c.UserId == userId), "CategoryId", "Name", transaction.CategoryId);
            return View(transaction);
        }

        // GET: Transactions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var userId = GetCurrentUserId();

            var transaction = await _context.Transactions
                .Include(t => t.Category)
                .FirstOrDefaultAsync(m => m.TransactionId == id && m.UserId == userId);

            if (transaction == null) return NotFound();

            return View(transaction);
        }

        // POST: Transactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetCurrentUserId();
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.TransactionId == id && t.UserId == userId);

            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TransactionExists(int id, string userId)
        {
            return _context.Transactions.Any(e => e.TransactionId == id && e.UserId == userId);
        }
    }
}