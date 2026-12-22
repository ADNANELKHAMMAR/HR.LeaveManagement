using Microsoft.EntityFrameworkCore;
using Application.Models.Identity;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Identity.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Identity.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContext;

        public UserService(UserManager<ApplicationUser> userManager,IHttpContextAccessor httpContext)
        {
            _userManager = userManager;
            this._httpContext = httpContext;
        }

        public string UserId { get => _httpContext.HttpContext.User?.FindFirstValue("uid"); }

        public bool IsAdministrator { get => _httpContext.HttpContext?.User?.IsInRole("Administrator") ?? false; }

        public async Task<Employee> GetEmployee(string userId)
        {
            var user =  await _userManager.FindByIdAsync(userId);
            return new Employee
            {
                Email = user.Email,
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName
            };
        }

        public async Task<Dictionary<string, Employee>> GetEmployeesByIds(IEnumerable<string> userIds)
        {
            var ids = userIds.Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
            if (ids.Count == 0)
            {
                return new Dictionary<string, Employee>();
            }
            var users = await _userManager.Users.Where(u => ids.Contains(u.Id)).ToListAsync();
            return users.ToDictionary(user => user.Id, user => new Employee
            {
                Email = user.Email,
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName
            });
        }

        public async Task<List<Employee>> GetEmployees()
        {
            var employees = await _userManager.GetUsersInRoleAsync("Employee");
            return employees.Select(user => new Employee
            {
                Email = user.Email,
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName
            }).ToList();
        }

        public async Task<List<Employee>> GetAllUsersWithRoles()
        {
            var users = _userManager.Users.ToList();
            var result = new List<Employee>();
            
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault() ?? "Employee";
                
                result.Add(new Employee
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Role = role
                });
            }
            
            return result;
        }
    }
}
