using System.Text.Json.Serialization;

namespace HR.LeaveManagement.BlazorUI.Services.Base
{
    public partial interface IClient
    {
        HttpClient httpClient { get; }

        // Custom methods for endpoints not in the generated client
        Task<int> LeaveAllocationsIndividualPOSTAsync(CreateIndividualLeaveAllocationRequest command);
        Task<BulkAllocationResponse> LeaveAllocationsBulkPOSTAsync(CreateBulkLeaveAllocationRequest command);
        Task<List<EmployeeWithRoleDto>> EmployeesWithRolesAsync();
        Task<List<PublicHolidayDto>> PublicHolidaysAsync(int year);
        Task<List<PublicHolidayDto>> StandardPublicHolidaysAsync(int year);
        Task SavePublicHolidaysAsync(int year, List<PublicHolidayDto> holidays);
    }

    // Request and response shapes for those endpoints. They mirror the API's commands,
    // so the Blazor app doesn't need a reference to the Application project.
    public class CreateIndividualLeaveAllocationRequest
    {
        [JsonPropertyName("employeeId")] public string EmployeeId { get; set; } = string.Empty;
        [JsonPropertyName("leaveTypeId")] public int LeaveTypeId { get; set; }
        [JsonPropertyName("numberOfDays")] public int NumberOfDays { get; set; }
        [JsonPropertyName("period")] public int Period { get; set; }
    }

    public class CreateBulkLeaveAllocationRequest
    {
        [JsonPropertyName("allocations")]
        public List<CreateIndividualLeaveAllocationRequest> Allocations { get; set; } = new();
    }

    public class BulkAllocationResponse
    {
        [JsonPropertyName("createdCount")] public int CreatedCount { get; set; }
    }

    public class PublicHolidayDto
    {
        [JsonPropertyName("id")] public int Id { get; set; }
        [JsonPropertyName("date")] public DateTime Date { get; set; }
        [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    }

    public class EmployeeWithRoleDto
    {
        [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
        [JsonPropertyName("email")] public string Email { get; set; } = string.Empty;
        [JsonPropertyName("firstName")] public string FirstName { get; set; } = string.Empty;
        [JsonPropertyName("lastName")] public string LastName { get; set; } = string.Empty;
        [JsonPropertyName("role")] public string Role { get; set; } = string.Empty;
    }

    // Fields the API now returns that the generated DTOs predate.
    public partial class LeaveRequestListDto
    {
        [JsonPropertyName("cancelled")] public bool Cancelled { get; set; }
        [JsonPropertyName("leaveTypeId")] public int LeaveTypeId { get; set; }
    }

    // The API now returns the employee on each allocation; the generated DTO predates that.
    public partial class LeaveAllocationDto
    {
        [JsonPropertyName("employeeId")] public string EmployeeId { get; set; } = string.Empty;
    }
}
