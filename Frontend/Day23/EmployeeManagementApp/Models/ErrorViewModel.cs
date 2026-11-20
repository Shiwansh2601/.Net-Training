namespace EmployeeManagementApp.Models
{
    /// <summary>
    /// ViewModel for rendering custom, user-friendly exception & error pages.
    /// Captures the HTTP request ID and diagnostics for troubleshooting.
    /// </summary>
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        public int StatusCode { get; set; } = 500;

        public string? ErrorMessage { get; set; }

        public string? Path { get; set; }

        public string? ExceptionType { get; set; }
    }
}
