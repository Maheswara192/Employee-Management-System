using System;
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
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Department
        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;

            var departments = from d in _context.Departments.Include(d => d.Employees)
                              select d;

            if (!string.IsNullOrEmpty(searchString))
            {
                departments = departments.Where(d => d.Name.ToLower().Contains(searchString.ToLower())
                                       || d.Code.ToLower().Contains(searchString.ToLower()));
            }

            ViewData["PageHeader"] = "Department Administration";
            return View(await departments.ToListAsync());
        }

        // GET: Department/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (department == null)
            {
                return NotFound();
            }

            ViewData["PageHeader"] = $"{department.Name} Profile";
            return View(department);
        }

        // GET: Department/Create
        public IActionResult Create()
        {
            ViewData["PageHeader"] = "Register Department";
            return View();
        }

        // POST: Department/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Code,Budget,Description")] Department department)
        {
            if (ModelState.IsValid)
            {
                // Check if Code is already used
                var existingCode = await _context.Departments
                    .AnyAsync(d => d.Code.ToLower() == department.Code.ToLower());

                if (existingCode)
                {
                    ModelState.AddModelError("Code", "A department with this code already exists.");
                    ViewData["PageHeader"] = "Register Department";
                    return View(department);
                }

                _context.Add(department);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Department '{department.Name}' registered successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["PageHeader"] = "Register Department";
            return View(department);
        }

        // GET: Department/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            ViewData["PageHeader"] = $"Modify {department.Name}";
            return View(department);
        }

        // POST: Department/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Code,Budget,Description")] Department department)
        {
            if (id != department.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Check if Code is already used by another department
                    var existingCode = await _context.Departments
                        .AnyAsync(d => d.Code.ToLower() == department.Code.ToLower() && d.Id != department.Id);

                    if (existingCode)
                    {
                        ModelState.AddModelError("Code", "A department with this code already exists.");
                        ViewData["PageHeader"] = $"Modify {department.Name}";
                        return View(department);
                    }

                    _context.Update(department);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Department '{department.Name}' updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DepartmentExists(department.Id))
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
            ViewData["PageHeader"] = $"Modify {department.Name}";
            return View(department);
        }

        // POST: Department/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
            {
                return NotFound();
            }

            // Check if department contains employees
            if (department.Employees != null && department.Employees.Any())
            {
                TempData["ErrorMessage"] = $"Cannot delete department '{department.Name}' because it has {department.Employees.Count} assigned employees. Reassign them first.";
                return RedirectToAction(nameof(Index));
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Department '{department.Name}' deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        private bool DepartmentExists(int id)
        {
            return _context.Departments.Any(e => e.Id == id);
        }
    }
}
