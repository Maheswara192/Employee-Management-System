using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using employee.Models;

namespace employee.Data
{
    public static class DbInitializer
    {
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public static void Initialize(ApplicationDbContext context)
        {
            // Ensure database is created (runs migrations/creates schema)
            context.Database.EnsureCreated();

            // Look for any Admin users.
            if (context.AdminUsers.Any())
            {
                return;   // DB has been seeded
            }

            // Seed Admin User
            var admin = new AdminUser
            {
                Email = "admin@company.com",
                PasswordHash = HashPassword("AdminPassword123!"),
                FullName = "System Administrator"
            };
            context.AdminUsers.Add(admin);

            // Seed Departments
            var departments = new Department[]
            {
                new Department { Name = "Engineering", Code = "ENG-02", Budget = 2500000.00m, Description = "Core software development, infrastructure, and technical operations." },
                new Department { Name = "Human Resources", Code = "HR-01", Budget = 500000.00m, Description = "Recruitment, onboarding, payroll, employee welfare, and compliance." },
                new Department { Name = "Marketing", Code = "MKT-03", Budget = 750000.00m, Description = "Brand management, digital marketing, public relations, and campaigns." },
                new Department { Name = "Finance", Code = "FIN-04", Budget = 1200000.00m, Description = "Financial planning, accounting, tax management, and procurement." }
            };

            foreach (var d in departments)
            {
                context.Departments.Add(d);
            }
            context.SaveChanges(); // Save to get the generated Department IDs

            // Seed Employees
            var engineeringId = departments.First(d => d.Code == "ENG-02").Id;
            var hrId = departments.First(d => d.Code == "HR-01").Id;
            var marketingId = departments.First(d => d.Code == "MKT-03").Id;
            var financeId = departments.First(d => d.Code == "FIN-04").Id;

            var employees = new Employee[]
            {
                new Employee { FirstName = "John", LastName = "Doe", Email = "john.doe@company.com", Phone = "+1 (555) 019-2834", Position = "Lead Software Engineer", Salary = 125000.00m, JoiningDate = DateTime.Today.AddYears(-3), Status = "Active", DepartmentId = engineeringId },
                new Employee { FirstName = "Alice", LastName = "Williams", Email = "alice.williams@company.com", Phone = "+1 (555) 014-9856", Position = "Senior Backend Developer", Salary = 98000.00m, JoiningDate = DateTime.Today.AddYears(-2), Status = "Active", DepartmentId = engineeringId },
                new Employee { FirstName = "David", LastName = "Miller", Email = "david.miller@company.com", Phone = "+1 (555) 012-4321", Position = "DevOps Engineer", Salary = 105000.00m, JoiningDate = DateTime.Today.AddMonths(-18), Status = "Active", DepartmentId = engineeringId },
                
                new Employee { FirstName = "Jane", LastName = "Smith", Email = "jane.smith@company.com", Phone = "+1 (555) 016-5782", Position = "HR Manager", Salary = 85000.00m, JoiningDate = DateTime.Today.AddYears(-4), Status = "Active", DepartmentId = hrId },
                new Employee { FirstName = "Sarah", LastName = "Connor", Email = "sarah.connor@company.com", Phone = "+1 (555) 017-6644", Position = "Talent Acquisition Specialist", Salary = 62000.00m, JoiningDate = DateTime.Today.AddMonths(-6), Status = "Active", DepartmentId = hrId },
                
                new Employee { FirstName = "Bob", LastName = "Johnson", Email = "bob.johnson@company.com", Phone = "+1 (555) 013-8899", Position = "Marketing Director", Salary = 110000.00m, JoiningDate = DateTime.Today.AddYears(-2), Status = "Active", DepartmentId = marketingId },
                new Employee { FirstName = "Emma", LastName = "Davis", Email = "emma.davis@company.com", Phone = "+1 (555) 015-3344", Position = "Content strategist", Salary = 58000.00m, JoiningDate = DateTime.Today.AddYears(-1), Status = "Active", DepartmentId = marketingId },
                
                new Employee { FirstName = "Charlie", LastName = "Brown", Email = "charlie.brown@company.com", Phone = "+1 (555) 011-2233", Position = "Financial Analyst", Salary = 78000.00m, JoiningDate = DateTime.Today.AddYears(-1), Status = "Inactive", DepartmentId = financeId }
            };

            foreach (var e in employees)
            {
                context.Employees.Add(e);
            }
            context.SaveChanges();
        }
    }
}
