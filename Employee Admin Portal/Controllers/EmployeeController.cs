using Microsoft.AspNetCore.Mvc;
using Employee_Admin_Portal.Models;
using Employee_Admin_Portal.Data;   
using Microsoft.EntityFrameworkCore;

namespace Employee_Admin_Portal.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        //Display all employees
        public async Task<IActionResult> Index()
        {
            return View(await _context.Employees.ToListAsync());
        }

        //GET: Employee/Create
        public IActionResult Create()
        {
            return View();
        }

        //POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if(ModelState.IsValid)
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

    }
}

