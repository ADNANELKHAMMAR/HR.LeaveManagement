using Application.Models.Identity;
using HR.LeaveManagement.Application.Models;
using HR.LeaveManagement.Application.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Contracts.Identity
{
    public interface IAuthService
    {
        Task<Result<AuthResponse>> Login(AuthRequest request);
        Task<Result<RegistrationResponse>> Register (RegistrationRequest request);
    }
}
