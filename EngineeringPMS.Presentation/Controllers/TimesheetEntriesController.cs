
using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Enums;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Application.Services;
using EngineeringPMS.Domain.Entities;
using EngineeringPMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EngineeringPMS.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TimesheetEntriesController : ControllerBase
    {
        private readonly ITimesheetEntryRepository _timesheetEntryRepository;
        private readonly TimesheetEntryService _timesheetEntryService;

        public TimesheetEntriesController(
            ITimesheetEntryRepository timesheetEntryRepository,
            TimesheetEntryService timesheetEntryService)
        {
            _timesheetEntryRepository = timesheetEntryRepository;
            _timesheetEntryService = timesheetEntryService;
        }


        // ==========================================
        // 1. Read Operations
        // ==========================================

        // GET: api/TimesheetEntries
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            IEnumerable<TimesheetEntry> timesheetEntries;

            if (User.IsInRole("Admin"))
            {
                timesheetEntries =
                    await _timesheetEntryRepository.GetAllAsync();
            }
            else
            {
                var userIdClaim =
                    User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized();
                }

                timesheetEntries =
                    await _timesheetEntryRepository.GetByUserIdAsync(userId);
            }

            var response = timesheetEntries.Select(entry =>
                new TimesheetEntryResponseDto
                {
                    Id = entry.Id,
                    UserName = entry.User.Username,
                    ProjectNumber = entry.Project.ProjectNumber,
                    ProjectName = entry.Project.Name,
                    WorkDate = entry.WorkDate,
                    HoursWorked = entry.HoursWorked,
                    Description = entry.Description
                });

            return Ok(response);
        }

        // GET: api/TimesheetEntries/filter
        [HttpGet("filter")]
        public async Task<IActionResult> GetFiltered(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? projectNumber = null,
            [FromQuery] DateOnly? startDate = null,
            [FromQuery] DateOnly? endDate = null)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest("Invalid pagination values.");
            }

            if (startDate.HasValue && endDate.HasValue &&
                endDate.Value < startDate.Value)
            {
                return BadRequest(
                    "End date cannot be earlier than start date.");
            }

            IEnumerable<TimesheetEntry> timesheetEntries;

            if (User.IsInRole("Admin"))
            {
                timesheetEntries =
                    await _timesheetEntryRepository.GetFilteredAsync(
                        pageNumber,
                        pageSize,
                        projectNumber,
                        startDate,
                        endDate);
            }
            else
            {
                var userIdClaim =
                    User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized();
                }

                timesheetEntries =
                    await _timesheetEntryRepository.GetFilteredByUserIdAsync(
                        userId,
                        pageNumber,
                        pageSize,
                        projectNumber,
                        startDate,
                        endDate);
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
                ClaimTypes.NameIdentifier)?.Value;

            return Ok(new { UserId = userId });
        }


        // GET: api/TimesheetEntries/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var timesheetEntry =
                await _timesheetEntryRepository.GetByIdAsync(id);

            if (timesheetEntry == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin"))
            {
                var userIdClaim =
                    User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized();
                }

                if (timesheetEntry.UserId != userId)
                {
                    return Forbid();
                }
            }

            var response = new TimesheetEntryResponseDto
            {
                Id = timesheetEntry.Id,
                UserName = timesheetEntry.User.Username,
                ProjectNumber = timesheetEntry.Project.ProjectNumber,
                ProjectName = timesheetEntry.Project.Name,
                WorkDate = timesheetEntry.WorkDate,
                HoursWorked = timesheetEntry.HoursWorked,
                Description = timesheetEntry.Description
            };

            return Ok(response);
        }
        


        // ==========================================
        // 2. Create Operations
        // ==========================================

        // POST: api/TimesheetEntries
        [HttpPost]
        public async Task<IActionResult> CreateTimesheetEntry(
            CreateTimesheetEntryRequestDto request)
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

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


        // ==========================================
        // 3. Update Operations
        // ==========================================

        // PUT: api/TimesheetEntries/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTimesheetEntry(
            int id,
            UpdateTimesheetEntryRequestDto request)
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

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

      



        // ==========================================
        // 4. Delete Operations
        // ==========================================

        // DELETE: api/TimesheetEntries/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTimesheetEntry(int id)
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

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


        // ==========================================
        // 5. Reporting Operations
        // ==========================================

        // GET: api/TimesheetEntries/monthly-project-hours?year=2026&month=12
        [Authorize(Policy = "AdminOnly")]
        [HttpGet("monthly-project-hours")]
        public async Task<IActionResult> GetMonthlyProjectHours(
            [FromQuery] int year,
            [FromQuery] int month)
        {
            if (year < 1 || year > 9999 ||
                month < 1 || month > 12)
            {
                return BadRequest("Invalid year or month.");
            }

            var report = await _timesheetEntryService
                .GetMonthlyProjectHoursAsync(year, month);

            return Ok(report);
        }


        [HttpGet("Timesheet-Summary")]
        public async Task<IActionResult> GetMyMonthlyProjectHours(
    [FromQuery] int year,
    [FromQuery] int month)
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
            {
                return Unauthorized();
            }

            if (year < 1 || year > 9999 ||
                month < 1 || month > 12)
            {
                return BadRequest("Invalid year or month.");
            }

            var report = await _timesheetEntryService
                .GetMonthlyProjectHoursByUserAsync(userId, year, month);

            return Ok(report);
        }
    }
}
