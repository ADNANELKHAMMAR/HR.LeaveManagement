namespace HR.LeaveManagement.BlazorUI.Models
{
    public class EmployeeVM
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}".Trim();

        public string Initials =>
            $"{(string.IsNullOrEmpty(FirstName) ? "" : FirstName[..1])}{(string.IsNullOrEmpty(LastName) ? "" : LastName[..1])}".ToUpperInvariant();
    }
}
