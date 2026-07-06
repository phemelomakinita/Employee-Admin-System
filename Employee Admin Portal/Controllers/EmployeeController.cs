using Microsoft.AspNetCore.Mvc;

namespace Employee_Admin_Portal.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return View();        
        }
    }
}
