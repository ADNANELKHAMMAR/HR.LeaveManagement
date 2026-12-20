using HR.LeaveManagement.Application.Contracts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveType.Commands.UpdateLeaveType
{
    public class UpdateLeaveTypeCommand : IRequest<Unit>, ICommande
    {
        public int Id { get; set; }
        public int DefaultDays { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
