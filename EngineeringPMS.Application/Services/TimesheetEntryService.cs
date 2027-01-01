using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Enums;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Domain.Entities;
using EngineeringPMS.Domain.Enum;
using EngineeringPMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;


namespace EngineeringPMS.Application.Services
{
    public class TimesheetEntryService
    {
        private readonly ITimesheetEntryRepository _timesheetEntryRepository;
        private readonly IProjectRepository _projectRepository;

        public TimesheetEntryService(
            ITimesheetEntryRepository timesheetEntryRepository,
            IProjectRepository projectRepository)
        {
            _timesheetEntryRepository = timesheetEntryRepository;
            _projectRepository = projectRepository;
        }

        // ==========================================
        // 1. Create Operations
        // ==========================================

        public async Task<CreateTimesheetEntryResult> CreateAsync(
            int userId,
            bool isAdmin,
            CreateTimesheetEntryRequestDto request)
        {
            var project = await _projectRepository
                .GetByProjectNumberAsync(request.ProjectNumber);

            if (project == null)
            {
                return new CreateTimesheetEntryResult
                {
                    Status = CreateTimesheetEntryStatus.ProjectNotFound
                };
            }

            if (project.Status != ProjectStatus.Active &&
                !(isAdmin && project.Status == ProjectStatus.Completed))
            {
                return new CreateTimesheetEntryResult
                {
                    Status = CreateTimesheetEntryStatus.InvalidProjectStatus
                };
            }

            var workDate = request.WorkDate
                .ToDateTime(TimeOnly.MinValue).Date;

            if (workDate < project.StartDate.Date ||
                workDate > project.EndDate.Date)
            {
                return new CreateTimesheetEntryResult
                {
                    Status = CreateTimesheetEntryStatus.WorkDateOutsideProjectDuration
                };
            }

            var entry = new TimesheetEntry
            {
                UserId = userId,
                ProjectId = project.Id,
                WorkDate = request.WorkDate,
                HoursWorked = request.HoursWorked,
                Description = request.Description
            };

            var saved = await _timesheetEntryRepository
                .TryAddWithinDailyHoursLimitAsync(entry, 12m);

            if (!saved)
            {
                return new CreateTimesheetEntryResult
                {
                    Status = CreateTimesheetEntryStatus.DailyHoursLimitExceeded
                };
            }

            var savedEntry = await _timesheetEntryRepository
                .GetByIdAsync(entry.Id);

            if (savedEntry == null)
            {
                throw new InvalidOperationException(
                    "The Timesheet Entry was saved but could not be retrieved.");
            }

            return new CreateTimesheetEntryResult
            {
                Status = CreateTimesheetEntryStatus.Success,
                EntryId = entry.Id,
                Data = new TimesheetEntryResponseDto
                {
                    UserName = savedEntry.User.Username,
                    ProjectNumber = savedEntry.Project.ProjectNumber,
                    ProjectName = savedEntry.Project.Name,
                    WorkDate = savedEntry.WorkDate,
                    HoursWorked = savedEntry.HoursWorked,
                    Description = savedEntry.Description
                }
            };
        }


        // ==========================================
        // 2. Update Operations
        // ==========================================

        public async Task<UpdateTimesheetEntryResult> UpdateAsync(
            int entryId,
            int userId,
            bool isAdmin,
            UpdateTimesheetEntryRequestDto request)
        {
            var existingEntry = await _timesheetEntryRepository
                .GetByIdAsync(entryId);

            if (existingEntry == null)
            {
                return new UpdateTimesheetEntryResult
                {
                    Status = UpdateTimesheetEntryStatus.NotFound
                };
            }

            if (!isAdmin && existingEntry.UserId != userId)
            {
                return new UpdateTimesheetEntryResult
                {
                    Status = UpdateTimesheetEntryStatus.Forbidden
                };
            }

            var project = existingEntry.Project;

            if (project == null)
            {
                return new UpdateTimesheetEntryResult
                {
                    Status = UpdateTimesheetEntryStatus.ProjectNotFound
                };
            }

            if (project.Status != ProjectStatus.Active &&
                !(isAdmin && project.Status == ProjectStatus.Completed))
            {
                return new UpdateTimesheetEntryResult
                {
                    Status = UpdateTimesheetEntryStatus.InvalidProjectStatus
                };
            }

            var updated = await _timesheetEntryRepository
                .TryUpdateWithinDailyHoursLimitAsync(
                    entryId,
                    request.HoursWorked,
                    request.Description,
                    12m);

            if (!updated)
            {
                return new UpdateTimesheetEntryResult
                {
                    Status = UpdateTimesheetEntryStatus.DailyHoursLimitExceeded
                };
            }

            var updatedEntry = await _timesheetEntryRepository
                .GetByIdAsync(entryId);

            if (updatedEntry == null)
            {
                throw new InvalidOperationException(
                    "The Timesheet Entry was updated but could not be retrieved.");
            }

            return new UpdateTimesheetEntryResult
            {
                Status = UpdateTimesheetEntryStatus.Success,
                EntryId = updatedEntry.Id,
                Data = new TimesheetEntryResponseDto
                {
                    UserName = updatedEntry.User.Username,
                    ProjectNumber = updatedEntry.Project.ProjectNumber,
                    ProjectName = updatedEntry.Project.Name,
                    WorkDate = updatedEntry.WorkDate,
                    HoursWorked = updatedEntry.HoursWorked,
                    Description = updatedEntry.Description
                }
            };
        }


        // ==========================================
        // 3. Delete Operations
        // ==========================================

        public async Task<DeleteTimesheetEntryResult> DeleteAsync(
            int entryId,
            int userId,
            bool isAdmin)
        {
            var existingEntry = await _timesheetEntryRepository
                .GetByIdAsync(entryId);

            if (existingEntry == null)
            {
                return new DeleteTimesheetEntryResult
                {
                    Status = DeleteTimesheetEntryStatus.NotFound
                };
            }

            if (!isAdmin && existingEntry.UserId != userId)
            {
                return new DeleteTimesheetEntryResult
                {
                    Status = DeleteTimesheetEntryStatus.Forbidden
                };
            }

            var deleted = await _timesheetEntryRepository
                .DeleteAsync(entryId);

            if (!deleted)
            {
                return new DeleteTimesheetEntryResult
                {
                    Status = DeleteTimesheetEntryStatus.NotFound
                };
            }

            return new DeleteTimesheetEntryResult
            {
                Status = DeleteTimesheetEntryStatus.Success
            };
        }


        // ==========================================
        // 4. Reporting Operations
        // ==========================================

        public async Task<IEnumerable<MonthlyProjectHoursDto>>
            GetMonthlyProjectHoursAsync(int year, int month)
        {
            if (year < 1 || year > 9999 || month < 1 || month > 12)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(month),
                    "A valid year and month must be provided.");
            }

            return await _timesheetEntryRepository
                .GetMonthlyProjectHoursAsync(year, month);
        }

        public async Task<IEnumerable<MonthlyProjectHoursDto>>
    GetMonthlyProjectHoursByUserAsync(int userId, int year, int month)
        {
            if (year < 1 || year > 9999 ||
                month < 1 || month > 12)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(month),
                    "A valid year and month must be provided.");
            }

            return await _timesheetEntryRepository
                .GetMonthlyProjectHoursByUserAsync(userId, year, month);
        }
    }
}







