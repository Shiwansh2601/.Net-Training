using System;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementApp.Data;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EmployeeManagementApp.Controllers
{
    /// <summary>
    /// Employee Controller handling all CRUD (Create, Read, Update, Delete)
    /// and partial PATCH operations for the Employee entity.
    /// 
    /// [Authorize] ensures only authenticated users can access any action inside this controller.
    /// Unauthenticated visitors are automatically redirected to /Account/Login.
    /// </summary>
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EmployeeController> _logger;

        // EF Core DbContext and ILogger are provided by ASP.NET Core Dependency Injection
        public EmployeeController(ApplicationDbContext context, ILogger<EmployeeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region READ Operations (Dashboard & Details)

        /// <summary>
        /// GET: /Employee or /Employee/Index
        /// READ operation: Retrieves and displays a list of employees with optional search and filters.
        /// Also computes aggregated statistics for dashboard KPI cards.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index(string? search, string? department, string? status)
        {
            try
            {
                // 1. Begin with an IQueryable query.
                // IQueryable builds SQL queries dynamically without executing them until materialized.
                var query = _context.Employees.AsNoTracking().AsQueryable();

                // 2. Fetch distinct department list for the filter dropdown
                var allDepartments = await _context.Employees
                    .Select(e => e.Department)
                    .Distinct()
                    .OrderBy(d => d)
                    .ToListAsync();

                // 3. Apply search filter if user entered any keywords (matches name, email, or designation)
                if (!string.IsNullOrWhiteSpace(search))
                {
                    var term = search.Trim().ToLower();
                    query = query.Where(e =>
                        e.FullName.ToLower().Contains(term) ||
                        e.Email.ToLower().Contains(term) ||
                        e.Designation.ToLower().Contains(term));
                }

                // 4. Apply Department filter if selected
                if (!string.IsNullOrWhiteSpace(department))
                {
                    query = query.Where(e => e.Department == department);
                }

                // 5. Apply Status filter if selected
                if (!string.IsNullOrWhiteSpace(status))
                {
                    query = query.Where(e => e.Status == status);
                }

                // 6. Order employees by newest first and execute query against SQL Server
                var filteredEmployees = await query.OrderByDescending(e => e.Id).ToListAsync();

                // 7. Calculate aggregate metrics for top KPI cards
                var allEmployees = await _context.Employees.AsNoTracking().ToListAsync();

                var viewModel = new EmployeeDashboardViewModel
                {
                    Employees = filteredEmployees,
                    TotalEmployees = allEmployees.Count,
                    ActiveEmployees = allEmployees.Count(e => e.Status == "Active"),
                    OnLeaveEmployees = allEmployees.Count(e => e.Status == "On Leave"),
                    InactiveEmployees = allEmployees.Count(e => e.Status == "Inactive"),
                    TotalPayroll = allEmployees.Sum(e => e.Salary),
                    TotalDepartments = allDepartments.Count,
                    SearchTerm = search,
                    SelectedDepartment = department,
                    SelectedStatus = status,
                    DepartmentList = allDepartments
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Exception handling: log error and provide friendly fallback
                _logger.LogError(ex, "Failed to load employee list.");
                TempData["ErrorMessage"] = "Could not load employee records from database. Please check connection.";
                return View(new EmployeeDashboardViewModel());
            }
        }

        /// <summary>
        /// GET: /Employee/Details/5
        /// READ operation: Shows full detailed information for a single employee record.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return BadRequest("Employee ID was not provided.");
            }

            try
            {
                var employee = await _context.Employees
                    .AsNoTracking()
                    .FirstOrDefaultAsync(m => m.Id == id.Value);

                if (employee == null)
                {
                    TempData["ErrorMessage"] = $"Employee with ID #{id.Value} could not be found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employee details for ID {Id}", id);
                TempData["ErrorMessage"] = "An error occurred while fetching employee details.";
                return RedirectToAction(nameof(Index));
            }
        }

        #endregion

        #region CREATE Operations

        /// <summary>
        /// GET: /Employee/Create
        /// Displays the blank form for adding a new employee.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            // Populate department dropdown options
            ViewBag.DepartmentOptions = GetDepartmentSelectList();
            ViewBag.StatusOptions = GetStatusSelectList();

            return View(new Employee { JoiningDate = DateTime.Today });
        }

        /// <summary>
        /// POST: /Employee/Create
        /// CREATE operation: Accepts the form submission, validates model state, and inserts into SQL Server.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            try
            {
                // 1. Check if an employee with the same email already exists
                var emailExists = await _context.Employees.AnyAsync(e => e.Email.ToLower() == employee.Email.ToLower());
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "An employee with this email address already exists.");
                }

                // 2. ModelState.IsValid checks all Data Annotations ([Required], [Range], [EmailAddress])
                if (ModelState.IsValid)
                {
                    employee.CreatedAt = DateTime.UtcNow;

                    // Add to EF Core ChangeTracker
                    _context.Employees.Add(employee);

                    // Execute INSERT SQL command in SQL Server
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Employee created successfully: {FullName} (ID: {Id})", employee.FullName, employee.Id);

                    TempData["SuccessMessage"] = $"Employee '{employee.FullName}' registered successfully!";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DbUpdateException dbEx)
            {
                // Handles database constraint violations (e.g. unique keys)
                _logger.LogError(dbEx, "Database update error during Employee creation.");
                ModelState.AddModelError(string.Empty, "Database error: unable to save employee. Ensure details are unique.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating employee.");
                ModelState.AddModelError(string.Empty, "An unexpected error occurred while saving. Please try again.");
            }

            // If validation failed, re-populate dropdowns and return the view with existing user input intact
            ViewBag.DepartmentOptions = GetDepartmentSelectList(employee.Department);
            ViewBag.StatusOptions = GetStatusSelectList(employee.Status);
            return View(employee);
        }

        #endregion

        #region UPDATE Operations (Full Edit)

        /// <summary>
        /// GET: /Employee/Edit/5
        /// Loads employee record and displays it in the edit form.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id.Value);
            if (employee == null)
            {
                TempData["ErrorMessage"] = "Employee not found.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DepartmentOptions = GetDepartmentSelectList(employee.Department);
            ViewBag.StatusOptions = GetStatusSelectList(employee.Status);

            return View(employee);
        }

        /// <summary>
        /// POST: /Employee/Edit/5
        /// Full UPDATE operation: Updates all properties of an existing employee.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.Id)
            {
                return BadRequest("ID mismatch.");
            }

            // Check if updated email conflicts with another employee's email
            var emailConflict = await _context.Employees.AnyAsync(e => e.Email.ToLower() == employee.Email.ToLower() && e.Id != id);
            if (emailConflict)
            {
                ModelState.AddModelError("Email", "Another employee is already registered with this email address.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // EF Core tracks modifications and generates UPDATE SQL statement
                    _context.Update(employee);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Employee '{employee.FullName}' updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Concurrency handling: in case the record was deleted or modified by someone else simultaneously
                    if (!await EmployeeExistsAsync(employee.Id))
                    {
                        TempData["ErrorMessage"] = "Employee was deleted by another user.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating employee with ID {Id}", id);
                    ModelState.AddModelError(string.Empty, "Could not update employee due to a server error.");
                }
            }

            ViewBag.DepartmentOptions = GetDepartmentSelectList(employee.Department);
            ViewBag.StatusOptions = GetStatusSelectList(employee.Status);
            return View(employee);
        }

        #endregion

        #region PATCH Operation (Partial Update via AJAX / REST)

        /// <summary>
        /// PATCH: /Employee/Patch
        /// PATCH OPERATION:
        /// Unlike PUT which updates the complete entity and requires all fields,
        /// PATCH allows updating ONLY selected fields (e.g. Salary, Department, Status)
        /// without touching or re-submitting other properties like Name, Email, Age, etc.
        /// 
        /// This is consumed via JavaScript `fetch` in our Index view for fast in-place editing!
        /// </summary>
        [HttpPatch]
        [Route("Employee/Patch")]
        public async Task<IActionResult> Patch([FromBody] PatchEmployeeDto dto)
        {
            try
            {
                if (dto == null || dto.Id <= 0)
                {
                    return BadRequest(new { success = false, message = "Invalid request payload or Employee ID." });
                }

                // 1. Retrieve the existing employee from the database
                var employee = await _context.Employees.FindAsync(dto.Id);
                if (employee == null)
                {
                    return NotFound(new { success = false, message = $"Employee with ID #{dto.Id} was not found." });
                }

                // 2. Only modify properties that were explicitly provided by the client:
                if (!string.IsNullOrWhiteSpace(dto.Department))
                {
                    employee.Department = dto.Department.Trim();
                }

                if (!string.IsNullOrWhiteSpace(dto.Designation))
                {
                    employee.Designation = dto.Designation.Trim();
                }

                if (dto.Salary.HasValue)
                {
                    if (dto.Salary.Value < 10000 || dto.Salary.Value > 1000000)
                    {
                        return BadRequest(new { success = false, message = "Salary must be between ₹10,000 and ₹1,000,000." });
                    }
                    employee.Salary = dto.Salary.Value;
                }

                if (!string.IsNullOrWhiteSpace(dto.Status))
                {
                    employee.Status = dto.Status.Trim();
                }

                // 3. Save changes in SQL Server
                await _context.SaveChangesAsync();

                _logger.LogInformation("Patched employee #{Id}: Dept={Dept}, Salary={Salary}, Status={Status}",
                    employee.Id, employee.Department, employee.Salary, employee.Status);

                // 4. Return updated data back as JSON for the client-side JavaScript to update the DOM
                return Json(new
                {
                    success = true,
                    message = $"Employee #{employee.Id} successfully updated via PATCH!",
                    data = new
                    {
                        id = employee.Id,
                        fullName = employee.FullName,
                        department = employee.Department,
                        designation = employee.Designation,
                        salary = employee.Salary.ToString("N2"),
                        status = employee.Status
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while performing PATCH operation on employee #{Id}", dto?.Id);
                return StatusCode(500, new { success = false, message = "Server error while updating employee via PATCH." });
            }
        }

        #endregion

        #region DELETE Operation

        /// <summary>
        /// POST: /Employee/Delete/5
        /// DELETE operation: Deletes an employee record from the database.
        /// 
        /// [Authorize(Roles = "Admin")]:
        /// Demonstrates Role-Based Authorization! Only users with the "Admin" role
        /// are permitted to delete employees. Standard users will be blocked and redirected to AccessDenied.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var employee = await _context.Employees.FindAsync(id);
                if (employee == null)
                {
                    TempData["ErrorMessage"] = "Employee already deleted or not found.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Employee #{Id} ('{FullName}') deleted by {User}", employee.Id, employee.FullName, User.Identity?.Name);

                TempData["SuccessMessage"] = $"Employee '{employee.FullName}' has been permanently deleted.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee #{Id}", id);
                TempData["ErrorMessage"] = "An error occurred while deleting the employee.";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Helper Methods

        private async Task<bool> EmployeeExistsAsync(int id)
        {
            return await _context.Employees.AnyAsync(e => e.Id == id);
        }

        private SelectList GetDepartmentSelectList(string? selectedValue = null)
        {
            var departments = new[] { "IT", "CS", "HR", "Finance", "Marketing", "Operations" };
            return new SelectList(departments, selectedValue);
        }

        private SelectList GetStatusSelectList(string? selectedValue = "Active")
        {
            var statuses = new[] { "Active", "On Leave", "Inactive" };
            return new SelectList(statuses, selectedValue);
        }

        #endregion
    }
}
