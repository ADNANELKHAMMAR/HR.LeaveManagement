using Application.Models.Identity;
using HR.LeaveManagement.Application.Contracts.Identity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.employee.Queries
{
    public class GetAllEmployeesQueryHandler : IRequestHandler<GetAllEmployeesQuery, List<Employee>>
    {
        private readonly IUserService _userService;

        public GetAllEmployeesQueryHandler(IUserService userService)
        {
            this._userService = userService;
        }
        public async Task<List<Employee>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
        {
            var Employees = await _userService.GetAllUsersWithRoles();
            return Employees;
        }
    }
}
