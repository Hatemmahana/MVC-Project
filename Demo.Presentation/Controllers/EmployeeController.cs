using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presenttation.Controllers
{
    public class EmployeeController(IEmployeeService employeeService) : Controller
    {
        private readonly IEmployeeService _employeeService = employeeService;

        public IActionResult Index()
        {
            var Employees = _employeeService.GetAllEmployees(false);
            return View(Employees);
        }

    }
}
