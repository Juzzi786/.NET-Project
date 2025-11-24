using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Personal_Expense_Tracker.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Personal_Expense_Tracker.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Helper method to get the current user's ID
        private string GetCurrentUserId()
        {
            return _userManager.GetUserId(User)!;
        }

        public async Task<IActionResult> Index(int? month, int? year)
        {
            var userId = GetCurrentUserId();
            DateTime today = DateTime.Today;

            // Use selected month/year or default to current month
            int selectedMonth = month ?? today.Month;
            int selectedYear = year ?? today.Year;

            DateTime startOfMonth = new DateTime(selectedYear, selectedMonth, 1);
            DateTime endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            // Fetch transactions for the selected month with Category included
            var transactions = await _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == userId && t.Date >= startOfMonth && t.Date <= endOfMonth)
                .OrderBy(t => t.Date)
                .ToListAsync();

            // Calculate Totals
            decimal totalIncome = transactions
                .Where(t => t.TransactionType == "Income")
                .Sum(t => t.Amount);

            decimal totalExpense = transactions
                .Where(t => t.TransactionType == "Expense")
                .Sum(t => t.Amount);

            decimal balance = totalIncome - totalExpense;

            // Category-wise breakdown (for expenses only)
            var categoryBreakdown = transactions
                .Where(t => t.TransactionType == "Expense")
                .GroupBy(t => t.Category!.Name)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    TotalAmount = g.Sum(t => t.Amount)
                })
                .OrderByDescending(x => x.TotalAmount)
                .ToList();

            // Separate Income and Expense transactions
            var incomeTransactions = transactions
                .Where(t => t.TransactionType == "Income")
                .ToList();

            var expenseTransactions = transactions
                .Where(t => t.TransactionType == "Expense")
                .ToList();

            // Pass data to the View using ViewBag
            var culture = new CultureInfo("en-IN");
            ViewBag.TotalIncome = totalIncome.ToString("C", culture);
            ViewBag.TotalExpense = totalExpense.ToString("C", culture);
            ViewBag.Balance = balance.ToString("C", culture);

            ViewBag.SelectedMonth = selectedMonth;
            ViewBag.SelectedYear = selectedYear;
            ViewBag.MonthName = new DateTime(selectedYear, selectedMonth, 1).ToString("MMMM yyyy");

            ViewBag.CategoryBreakdown = categoryBreakdown;
            ViewBag.IncomeTransactions = incomeTransactions;
            ViewBag.ExpenseTransactions = expenseTransactions;

            // For chart data (JSON format)
            ViewBag.CategoryLabels = string.Join(",", categoryBreakdown.Select(c => $"'{c.CategoryName}'"));
            ViewBag.CategoryValues = string.Join(",", categoryBreakdown.Select(c => c.TotalAmount));

            return View();
        }
    }
}