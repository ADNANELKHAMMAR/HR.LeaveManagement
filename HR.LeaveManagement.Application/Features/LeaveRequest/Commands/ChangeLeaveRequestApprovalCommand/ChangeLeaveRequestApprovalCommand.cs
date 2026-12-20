using HR.LeaveManagement.Application.Contracts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Commands.ChangeLeaveRequestApprovalCommand
{
    public class ChangeLeaveRequestApprovalCommand: IRequest<Unit>, ICommande
    {
        public int Id { get; set; }
        public bool Approved { get; set; }
    }
}
