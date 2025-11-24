using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Personal_Expense_Tracker.Data; // <-- ADD UNDERSCORE
using Personal_Expense_Tracker.Models; // <-- ADD UNDERSCORE
using System.Linq;
using System.Threading.Tasks;

namespace Personal_Expense_Tracker.Controllers // <-- ADD UNDERSCORE
{
    [Authorize] // 1. Ensures only logged-in users can access this page
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager; // 2. Added user manager

        public CategoriesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager; // 3. Initialize user manager
        }

        // 4. Helper method to get the current user's ID
        private string GetCurrentUserId()
        {
            return _userManager.GetUserId(User)!;
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            // 5. Modified to ONLY get categories for the current user
            var categories = await _context.Categories.Where(c => c.UserId == userId).ToListAsync();
            return View(categories);
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var userId = GetCurrentUserId();

            var category = await _context.Categories
                // 6. Check for both CategoryId AND UserId
                .FirstOrDefaultAsync(m => m.CategoryId == id && m.UserId == userId);

            if (category == null) return NotFound(); // Not found or not their category

            return View(category);
        }

        // GET: Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryId,Name")] Category category)
        {
            var userId = GetCurrentUserId();
            category.UserId = userId; // 7. Set the UserId on the new category

            // Remove UserId from validation, since we set it manually
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var userId = GetCurrentUserId();

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == id && c.UserId == userId);

            if (category == null) return NotFound();
            return View(category);
        }

        // POST: Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CategoryId,Name")] Category category)
        {
            if (id != category.CategoryId) return NotFound();

            var userId = GetCurrentUserId();
            category.UserId = userId; // 8. Ensure UserId is set correctly on update

            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                try
                {
                    // 9. Verify the user owns this category before updating
                    var originalCategory = await _context.Categories
                        .AsNoTracking()
                        .FirstOrDefaultAsync(c => c.CategoryId == id && c.UserId == userId);

                    if (originalCategory == null) return NotFound(); // User doesn't own this

                    _context.Update(category);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.CategoryId, userId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var userId = GetCurrentUserId();

            var category = await _context.Categories
                .FirstOrDefaultAsync(m => m.CategoryId == id && m.UserId == userId);

            if (category == null) return NotFound();

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetCurrentUserId();
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == id && c.UserId == userId);

            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool CategoryExists(int id, string userId)
        {
            return _context.Categories.Any(e => e.CategoryId == id && e.UserId == userId);
        }
    }
}