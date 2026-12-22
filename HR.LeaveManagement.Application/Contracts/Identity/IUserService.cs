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
        Task<List<Employee>> GetAllUsersWithRoles();
        public string UserId { get;  }
        // True when the signed-in user has the Administrator role.
        bool IsAdministrator { get; }
    }
}
