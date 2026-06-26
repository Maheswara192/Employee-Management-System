using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using employee.Data;
using employee.Models;

namespace employee.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Employee
        public async Task<IActionResult> Index(string searchString, int? departmentId, string statusFilter)
        {
            ViewData["CurrentSearch"] = searchString;
            ViewData["CurrentDept"] = departmentId;
            ViewData["CurrentStatus"] = statusFilter;
            ViewData["Departments"] = new SelectList(await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", departmentId);

            var employees = _context.Employees.Include(e => e.Department).AsQueryable();

            // Search Filter
            if (!string.IsNullOrEmpty(searchString))
            {
                var lowerSearch = searchString.ToLower();
                employees = employees.Where(e => e.FirstName.ToLower().Contains(lowerSearch)
                                              || e.LastName.ToLower().Contains(lowerSearch)
                                              || e.Email.ToLower().Contains(lowerSearch)
                                              || e.Position.ToLower().Contains(lowerSearch));
            }

            // Department Filter
            if (departmentId.HasValue)
            {
                employees = employees.Where(e => e.DepartmentId == departmentId.Value);
            }

            // Status Filter
            if (!string.IsNullOrEmpty(statusFilter) && (statusFilter == "Active" || statusFilter == "Inactive"))
            {
                employees = employees.Where(e => e.Status == statusFilter);
            }

            ViewData["PageHeader"] = "Employee Directory";
            return View(await employees.OrderBy(e => e.FirstName).ThenBy(e => e.LastName).ToListAsync());
        }

        // GET: Employee/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (employee == null)
            {
                return NotFound();
            }

            ViewData["PageHeader"] = $"{employee.FullName} Profile";
            return View(employee);
        }

        // GET: Employee/Create
        public async Task<IActionResult> Create()
        {
            var depts = await _context.Departments.OrderBy(d => d.Name).ToListAsync();
            ViewData["DepartmentId"] = new SelectList(depts, "Id", "Name");
            ViewData["PageHeader"] = "Add New Employee";
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FirstName,LastName,Email,Phone,Position,Salary,JoiningDate,Status,DepartmentId")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                var existingEmail = await _context.Employees.AnyAsync(e => e.Email.ToLower() == employee.Email.ToLower());
                if (existingEmail)
                {
                    ModelState.AddModelError("Email", "An employee with this email address is already registered.");
                    var depts = await _context.Departments.OrderBy(d => d.Name).ToListAsync();
                    ViewData["DepartmentId"] = new SelectList(depts, "Id", "Name", employee.DepartmentId);
                    ViewData["PageHeader"] = "Add New Employee";
                    return View(employee);
                }

                _context.Add(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Employee '{employee.FullName}' registered successfully!";
                return RedirectToAction(nameof(Index));
            }
            
            var departments = await _context.Departments.OrderBy(d => d.Name).ToListAsync();
            ViewData["DepartmentId"] = new SelectList(departments, "Id", "Name", employee.DepartmentId);
            ViewData["PageHeader"] = "Add New Employee";
            return View(employee);
        }

        // GET: Employee/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            var depts = await _context.Departments.OrderBy(d => d.Name).ToListAsync();
            ViewData["DepartmentId"] = new SelectList(depts, "Id", "Name", employee.DepartmentId);
            ViewData["PageHeader"] = $"Modify {employee.FullName}";
            return View(employee);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Email,Phone,Position,Salary,JoiningDate,Status,DepartmentId")] Employee employee)
        {
            if (id != employee.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Check if email already exists in other records
                    var existingEmail = await _context.Employees.AnyAsync(e => e.Email.ToLower() == employee.Email.ToLower() && e.Id != employee.Id);
                    if (existingEmail)
                    {
                        ModelState.AddModelError("Email", "An employee with this email address is already registered.");
                        var depts = await _context.Departments.OrderBy(d => d.Name).ToListAsync();
                        ViewData["DepartmentId"] = new SelectList(depts, "Id", "Name", employee.DepartmentId);
                        ViewData["PageHeader"] = $"Modify {employee.FullName}";
                        return View(employee);
                    }

                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Employee '{employee.FullName}' updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            
            var departments = await _context.Departments.OrderBy(d => d.Name).ToListAsync();
            ViewData["DepartmentId"] = new SelectList(departments, "Id", "Name", employee.DepartmentId);
            ViewData["PageHeader"] = $"Modify {employee.FullName}";
            return View(employee);
        }

        // POST: Employee/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Employee '{employee.FullName}' deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.Id == id);
        }
    }
}
