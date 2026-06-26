using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using employee.Data;
using employee.Models;

namespace employee.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var totalEmployees = await _context.Employees.CountAsync();
            var activeEmployees = await _context.Employees.CountAsync(e => e.Status == "Active");
            var inactiveEmployees = totalEmployees - activeEmployees;

            var totalDepartments = await _context.Departments.CountAsync();
            
            var averageSalary = 0.00m;
            if (activeEmployees > 0)
            {
                var activeSalaries = await _context.Employees
                    .Where(e => e.Status == "Active")
                    .Select(e => e.Salary)
                    .ToListAsync();
                averageSalary = activeSalaries.Any() ? activeSalaries.Average() : 0.00m;
            }

            var departmentBudgets = await _context.Departments
                .Select(d => d.Budget)
                .ToListAsync();
            var totalBudget = departmentBudgets.Sum();

            // Fetch department breakdown stats
            var deptStats = await _context.Departments
                .Select(d => new DepartmentStat
                {
                    DepartmentName = d.Name,
                    DepartmentCode = d.Code,
                    EmployeeCount = d.Employees != null ? d.Employees.Count() : 0,
                    Budget = d.Budget
                })
                .ToListAsync();

            // Recent 5 employees
            var recentEmployees = await _context.Employees
                .Include(e => e.Department)
                .OrderByDescending(e => e.JoiningDate)
                .ThenByDescending(e => e.Id)
                .Take(5)
                .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                TotalEmployees = totalEmployees,
                ActiveEmployees = activeEmployees,
                InactiveEmployees = inactiveEmployees,
                TotalDepartments = totalDepartments,
                AverageSalary = averageSalary,
                TotalBudget = totalBudget,
                DepartmentStats = deptStats,
                RecentEmployees = recentEmployees
            };

            ViewData["PageHeader"] = "Dashboard Analytics";
            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            ViewData["PageHeader"] = "Privacy Policy";
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
