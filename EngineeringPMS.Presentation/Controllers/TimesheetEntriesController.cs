using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EngineeringPMS.Presentation.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TimesheetEntriesController : Controller
    {
        
        private readonly ITimesheetEntryRepository _timesheetEntryRepository;
        // Constructor injection of the repository
        public TimesheetEntriesController(ITimesheetEntryRepository timesheetEntryRepository)
        {
            _timesheetEntryRepository = timesheetEntryRepository;
        }





        // GET: api/TimesheetEntries/current-user
        [HttpGet("current-user")]
        public IActionResult GetCurrentUserId()
        {
            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            return Ok(new { UserId = userId });
        }

        // POST: api/TimesheetEntries/Create
        [HttpPost]
        public async Task<IActionResult> CreateTimesheetEntry(CreateTimesheetEntryRequestDto request)
        {
            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var timesheetEntry = new TimesheetEntry
            {
                ProjectName = request.ProjectName,
                WorkDate = request.WorkDate,
                HoursWorked = request.HoursWorked,
                Description = request.Description
            };

            await _timesheetEntryRepository.AddAsync(timesheetEntry);

            return CreatedAtAction(
                nameof(CreateTimesheetEntry),
                timesheetEntry);
        }

    }

}
