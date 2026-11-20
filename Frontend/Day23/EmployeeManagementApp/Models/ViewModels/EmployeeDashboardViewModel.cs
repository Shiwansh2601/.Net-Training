using System.Collections.Generic;

namespace EmployeeManagementApp.Models.ViewModels
{
    /// <summary>
    /// ViewModel for the Employee Index / Dashboard view.
    /// Bundles employee records alongside aggregated metrics for neat UI cards.
    /// </summary>
    public class EmployeeDashboardViewModel
    {
        public IEnumerable<Employee> Employees { get; set; } = new List<Employee>();

        // Summary metrics for KPI dashboard cards
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int OnLeaveEmployees { get; set; }
        public int InactiveEmployees { get; set; }
        public decimal TotalPayroll { get; set; }
        public int TotalDepartments { get; set; }

        // Filter & Search states (to preserve values in Razor view inputs)
        public string? SearchTerm { get; set; }
        public string? SelectedDepartment { get; set; }
        public string? SelectedStatus { get; set; }

        // List of all distinct departments for the dropdown filter
        public List<string> DepartmentList { get; set; } = new List<string>();
    }
}
