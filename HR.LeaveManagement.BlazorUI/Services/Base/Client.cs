using System.Net.Http.Json;

namespace HR.LeaveManagement.BlazorUI.Services.Base
{
    // Hand-written calls for endpoints that the generated ServiceClient.cs doesn't cover yet.
    // Failures throw ApiException, like the generated methods, so BaseHttpService can turn
    // the API's validation errors into a message for the user.
    public partial class Client : IClient
    {
        public HttpClient httpClient
        {
            get { return _httpClient; }
        }

        public async Task<int> LeaveAllocationsIndividualPOSTAsync(CreateIndividualLeaveAllocationRequest command)
        {
            var response = await _httpClient.PostAsJsonAsync("api/LeaveAllocations/individual", command);
            await EnsureSuccessAsync(response);
            return await response.Content.ReadFromJsonAsync<int>();
        }

        public async Task<BulkAllocationResponse> LeaveAllocationsBulkPOSTAsync(CreateBulkLeaveAllocationRequest command)
        {
            var response = await _httpClient.PostAsJsonAsync("api/LeaveAllocations/bulk", command);
            await EnsureSuccessAsync(response);
            return await response.Content.ReadFromJsonAsync<BulkAllocationResponse>() ?? new BulkAllocationResponse();
        }

        public async Task<List<EmployeeWithRoleDto>> EmployeesWithRolesAsync()
        {
            var response = await _httpClient.GetAsync("api/Employee");
            await EnsureSuccessAsync(response);
            return await response.Content.ReadFromJsonAsync<List<EmployeeWithRoleDto>>() ?? new List<EmployeeWithRoleDto>();
        }

        public async Task<List<PublicHolidayDto>> PublicHolidaysAsync(int year)
        {
            var response = await _httpClient.GetAsync($"api/PublicHolidays?year={year}");
            await EnsureSuccessAsync(response);
            return await response.Content.ReadFromJsonAsync<List<PublicHolidayDto>>() ?? new List<PublicHolidayDto>();
        }

        public async Task<List<PublicHolidayDto>> StandardPublicHolidaysAsync(int year)
        {
            var response = await _httpClient.GetAsync($"api/PublicHolidays/standard?year={year}");
            await EnsureSuccessAsync(response);
            return await response.Content.ReadFromJsonAsync<List<PublicHolidayDto>>() ?? new List<PublicHolidayDto>();
        }

        public async Task SavePublicHolidaysAsync(int year, List<PublicHolidayDto> holidays)
        {
            var body = holidays.Select(h => new { date = h.Date.ToString("yyyy-MM-dd"), name = h.Name });
            var response = await _httpClient.PutAsJsonAsync($"api/PublicHolidays/{year}", body);
            await EnsureSuccessAsync(response);
        }

        private static async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            var body = await response.Content.ReadAsStringAsync();
            var headers = response.Headers.ToDictionary(h => h.Key, h => h.Value);
            throw new ApiException("The HTTP status code of the response was not expected (" + (int)response.StatusCode + ").",
                (int)response.StatusCode, body, headers, null);
        }
    }
}
