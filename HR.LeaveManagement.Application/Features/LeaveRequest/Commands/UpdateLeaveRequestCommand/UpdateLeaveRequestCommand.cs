using HR.LeaveManagement.Application.Contracts;
using HR.LeaveManagement.Application.Features.LeaveRequest.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Commands.UpdateLeaveRequestCommand
{
    public class UpdateLeaveRequestCommand : BaseLeaveRequest,IRequest<Unit>, ICommande
    {
        public int Id { get; set; }
        public string? RequestComments { get; set; }  // optional
        public bool Canceled { get; set; }
    }
}
