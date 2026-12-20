using AutoMapper;
using Blazored.LocalStorage;
using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models;
using HR.LeaveManagement.BlazorUI.Services.Base;

namespace HR.LeaveManagement.BlazorUI.Services
{
    // Reads the employee list from the API (GET api/Employee, administrators only).
    public class EmployeeService : BaseHttpService, IEmployeeService
    {
        private readonly IMapper _mapper;

        public EmployeeService(IClient client, ILocalStorageService localStorage, IMapper mapper) : base(client, localStorage)
        {
            _mapper = mapper;
        }

        public async Task<List<EmployeeVM>> GetEmployeesWithRoles()
        {
            var employees = await _client.EmployeesWithRolesAsync();
            return _mapper.Map<List<EmployeeVM>>(employees);
        }
    }
}
