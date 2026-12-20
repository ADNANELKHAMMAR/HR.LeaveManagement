using HR.LeaveManagement.Application.Contracts;
using HR.LeaveManagement.Application.Features.LeaveRequest.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Commands.CreateLeaveRequestCommand
{
    public class CreateLeaveRequestCommand : BaseLeaveRequest,IRequest<int>, ICommande
    {
        public string? RequestComments { get; set; }  // optional
    }
}
