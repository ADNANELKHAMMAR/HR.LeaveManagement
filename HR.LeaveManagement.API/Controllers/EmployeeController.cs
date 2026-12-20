using Application.Models.Identity;
using HR.LeaveManagement.Application.Features.employee.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HR.LeaveManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EmployeeController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<List<Employee>>> GetAllEmployeesWithRoles()
        {
            var Employees = await _mediator.Send(new GetAllEmployeesQuery());
            return Ok(Employees);
        }
    }
}
