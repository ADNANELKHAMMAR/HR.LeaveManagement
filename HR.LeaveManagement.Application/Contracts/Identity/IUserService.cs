using Application.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Contracts.Identity
{
    public interface IUserService
    {
        Task<List<Employee>> GetEmployees();
        Task<Employee> GetEmployee(string userId);
        // Several employees in one query, keyed by user id. Unknown ids are left out.
        Task<Dictionary<string, Employee>> GetEmployeesByIds(IEnumerable<string> userIds);
        Task<List<Employee>> GetAllUsersWithRoles();
        public string UserId { get;  }
        // True when the signed-in user has the Administrator role.
        bool IsAdministrator { get; }
    }
}
