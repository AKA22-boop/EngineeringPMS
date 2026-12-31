using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Enums;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Application.Services;
using EngineeringPMS.Domain.Entities;
using EngineeringPMS.Domain.Enum;
using EngineeringPMS.Domain.Enums;
using EngineeringPMS.Infrastructure.Repositories;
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
        private readonly IProjectRepository _projectRepository;
        private readonly TimesheetEntryService _timesheetEntryService;



        // Constructor injection of the repository
        public TimesheetEntriesController(
             ITimesheetEntryRepository timesheetEntryRepository,
             IProjectRepository projectRepository,
             TimesheetEntryService timesheetEntryService)
        {
            _timesheetEntryRepository = timesheetEntryRepository;
            _projectRepository = projectRepository;
            _timesheetEntryService = timesheetEntryService;

        }

        // GET: api/TimesheetEntries
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            IEnumerable<TimesheetEntry> timesheetEntries;

            // Admin can view all employees' entries
            if (User.IsInRole("Admin"))
            {
                timesheetEntries =
                    await _timesheetEntryRepository.GetAllAsync();
            }
            else
            {
                // Get current UserId from JWT Token
                var userIdClaim = User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized();
                }

                // Employee can view only their own entries
                timesheetEntries =
                    await _timesheetEntryRepository.GetByUserIdAsync(userId);
            }

            var response = timesheetEntries.Select(entry =>
                new TimesheetEntryResponseDto
                {
                    UserName = entry.User.Username,
                    ProjectNumber = entry.Project.ProjectNumber,
                    ProjectName = entry.Project.Name,
                    WorkDate = entry.WorkDate,
                    HoursWorked = entry.HoursWorked,
                    Description = entry.Description
                });

            return Ok(response);
        }

        // GET: api/TimesheetEntries/current-user
        [HttpGet("current-user")]
        public IActionResult GetCurrentUserId()
        {
            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            return Ok(new { UserId = userId });
        }

        // GET: api/TimesheetEntries/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var timesheetEntry = await _timesheetEntryRepository.GetByIdAsync(id);

            if (timesheetEntry == null)
            {
                return NotFound();
            }

            // Admin can access all timesheet entries
            if (!User.IsInRole("Admin"))
            {
                var userIdClaim = User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized();
                }

                // Employee can access only their own entries
                if (timesheetEntry.UserId != userId)
                {
                    return Forbid();
                }
            }

            var response = new TimesheetEntryResponseDto
            {
                UserName = timesheetEntry.User.Username,
                ProjectNumber = timesheetEntry.Project.ProjectNumber,
                ProjectName = timesheetEntry.Project.Name,
                WorkDate = timesheetEntry.WorkDate,
                HoursWorked = timesheetEntry.HoursWorked,
                Description = timesheetEntry.Description
            };

            return Ok(response);
        }

        // POST: api/TimesheetEntries/Create
        [HttpPost]
        public async Task<IActionResult> CreateTimesheetEntry(
     CreateTimesheetEntryRequestDto request)
        {
            var userIdClaim = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _timesheetEntryService.CreateAsync(
                userId,
                User.IsInRole("Admin"),
                request);

            switch (result.Status)
            {
                case CreateTimesheetEntryStatus.Success:

                    return CreatedAtAction(
                        nameof(GetById),
                        new { id = result.EntryId },
                        result.Data);

                case CreateTimesheetEntryStatus.ProjectNotFound:
                    return NotFound("Project not found.");

                case CreateTimesheetEntryStatus.InvalidProjectStatus:
                    return BadRequest(
                        "Cannot log hours for this project status.");

                case CreateTimesheetEntryStatus.WorkDateOutsideProjectDuration:
                    return BadRequest(
                        "Work date must be within the project duration.");

                case CreateTimesheetEntryStatus.DailyHoursLimitExceeded:
                    return BadRequest(
                        "Total working hours cannot exceed 12 hours per day.");

                default:
                    return StatusCode(500);
            }
        }


        // PUT: api/TimesheetEntries/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTimesheetEntry(
            int id,
            UpdateTimesheetEntryRequestDto request)
        {
            var userIdClaim = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _timesheetEntryService.UpdateAsync(
                id,
                userId,
                User.IsInRole("Admin"),
                request);

            switch (result.Status)
            {
                case UpdateTimesheetEntryStatus.Success:
                    return Ok(result.Data);

                case UpdateTimesheetEntryStatus.NotFound:
                    return NotFound("Timesheet entry not found.");

                case UpdateTimesheetEntryStatus.Forbidden:
                    return Forbid();

                case UpdateTimesheetEntryStatus.ProjectNotFound:
                    return NotFound("Project not found.");

                case UpdateTimesheetEntryStatus.InvalidProjectStatus:
                    return BadRequest(
                        "Cannot update hours for this project status.");

                case UpdateTimesheetEntryStatus.DailyHoursLimitExceeded:
                    return BadRequest(
                        "Total working hours cannot exceed 12 hours per day.");

                default:
                    return StatusCode(500);
            }
        }

        // DELETE: api/TimesheetEntries/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTimesheetEntry(int id)
        {
            var userIdClaim = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _timesheetEntryService.DeleteAsync(
                id,
                userId,
                User.IsInRole("Admin"));

            switch (result.Status)
            {
                case DeleteTimesheetEntryStatus.Success:
                    return NoContent();

                case DeleteTimesheetEntryStatus.NotFound:
                    return NotFound("Timesheet entry not found.");

                case DeleteTimesheetEntryStatus.Forbidden:
                    return Forbid();

                default:
                    return StatusCode(500);
            }
        }

    }
}
