using Microsoft.AspNetCore.Mvc;
using SpendSmart.Models;
using System.Linq;

namespace SpendSmart.Controllers
{
    public class UserController : Controller
    {
        private readonly SpendSmartDbContext _context;

        public UserController(SpendSmartDbContext context)
        {
            _context = context;
        }

        // List all users
        public IActionResult Index()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        // Show form to create user
        public IActionResult Create()
        {
            return View(new User());
        }

        [HttpPost]
        public IActionResult Create(User model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Users.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // Show user's expenses
        public IActionResult Details(int id)
        {
            var user = _context.Users
                        .Where(u => u.UserId == id)
                        .Select(u => new
                        {
                            u.UserId,
                            u.Name,
                            u.Age,
                            u.Address,
                            u.Profession,
                            Expenses = u.Expenses.ToList()
                        })
                        .FirstOrDefault();

            if (user == null)
                return NotFound();

            return View(user);
        }
    }
}
