using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SpendSmart.Models;
using System.Diagnostics;
using System.Linq;

namespace SpendSmart.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SpendSmartDbContext _context;

        public HomeController(ILogger<HomeController> logger, SpendSmartDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // LIST ALL EXPENSES
        public IActionResult Expenses()
        {
            var allExpenses = _context.Expenses.ToList();
            var totalExpenses = allExpenses.Sum(x => x.Value);
            ViewBag.TotalExpenses = totalExpenses;
            return View(allExpenses);   // Sends List<Expense> to View
        }

        // SHOW CREATE FORM
        public IActionResult CreateEditExpense(int? id)
        {
            ViewBag.Users = _context.Users.ToList(); // Pass users for dropdown

            if (id != null)
            {
                var expense = _context.Expenses.FirstOrDefault(e => e.Id == id);
                if (expense == null)
                    return NotFound();

                return View(expense);
            }

            return View(new Expense());
        }
        public IActionResult DeleteExpense(int id)
        {
            var expenseInDb = _context.Expenses.SingleOrDefault(expense => expense.Id == id);

                _context.Expenses.Remove(expenseInDb);
                _context.SaveChanges();

                return RedirectToAction("Expenses");

            
        }


        // PROCESS SUBMITTED FORM
        [HttpPost]
        public IActionResult CreateEditExpenseForm(Expense model)
        {
            if (model.Id == 0)
            {
                // Create
                _context.Expenses.Add(model);
            } else
            {
                // Editing
                _context.Expenses.Update(model);
            }

                _context.SaveChanges();

                return RedirectToAction("Expenses");
            }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
