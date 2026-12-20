using HR.LeaveManagement.Application.Features.PublicHoliday.Commands.SetYearHolidays;
using HR.LeaveManagement.Application.Features.PublicHoliday.Queries.GetPublicHolidays;
using HR.LeaveManagement.Application.Features.PublicHoliday.Queries.GetStandardHolidays;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HR.LeaveManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PublicHolidaysController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PublicHolidaysController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET api/PublicHolidays?year=2026 - everyone can read them (the request form counts days with them).
        [HttpGet]
        public async Task<ActionResult<List<PublicHolidayDto>>> Get([FromQuery] int? year)
        {
            return Ok(await _mediator.Send(new GetPublicHolidaysQuery(year ?? DateTime.Today.Year)));
        }

        // GET api/PublicHolidays/standard?year=2027 - the suggested list, not saved.
        [HttpGet("standard")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<List<PublicHolidayDto>>> GetStandard([FromQuery] int? year)
        {
            return Ok(await _mediator.Send(new GetStandardHolidaysQuery(year ?? DateTime.Today.Year)));
        }

        // PUT api/PublicHolidays/2026 - replaces the year's holidays with this list.
        [HttpPut("{year:int}")]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Put(int year, List<HolidayItem> holidays)
        {
            await _mediator.Send(new SetYearHolidaysCommand { Year = year, Holidays = holidays ?? new() });
            return NoContent();
        }
    }
}
