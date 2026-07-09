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
        public async Task<IActionResult> Index(string searchString, string department)
        {
            { }
            var employees = _context.Employees.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                { }
                employees = employees.Where(e =>
                e.FirstName.Contains(searchString) || e.LastName.Contains(searchString) ||
                e.Email.Contains(searchString));
                { }
            }
            if (!string.IsNullOrEmpty(department))
            {
                { }
                employees = employees.Where(e => e.Department == department);
                { }
            }
            // Send departments to the view
            ViewBag.Departments = await _context.Employees
            .Select(e => e.Department)
            .Distinct()
            .ToListAsync();
            return View(await employees.ToListAsync());
            { }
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

        //GET: Employee/Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);

            if(employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        //POST: Employee/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        { 
           if(id != employee.Id)
            {
                return NotFound();
            }

           if (ModelState.IsValid)
            {
                _context.Update(employee);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        //GET: Employee/Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FirstOrDefaultAsync(m =>  m.Id == id);  

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        //POST: Employee/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if(employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

