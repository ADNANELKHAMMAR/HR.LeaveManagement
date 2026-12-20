using Application.Models.Identity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.employee.Queries
{
        public record GetAllEmployeesQuery : IRequest<List<Employee>>;
}
