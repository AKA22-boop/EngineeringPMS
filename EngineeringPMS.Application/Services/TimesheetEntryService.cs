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

            var workDate = request.WorkDate.ToDateTime(TimeOnly.MinValue).Date;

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

        
        public async Task<UpdateTimesheetEntryResult> UpdateAsync(
        int entryId,
        int userId,
        bool isAdmin,
        UpdateTimesheetEntryRequestDto request)
        {
            // 1. Retrieve the existing Timesheet Entry.
            var existingEntry = await _timesheetEntryRepository
                .GetByIdAsync(entryId);

            if (existingEntry == null)
            {
                return new UpdateTimesheetEntryResult
                {
                    Status = UpdateTimesheetEntryStatus.NotFound
                };
            }

            // 2. Verify ownership.
            if (!isAdmin && existingEntry.UserId != userId)
            {
                return new UpdateTimesheetEntryResult
                {
                    Status = UpdateTimesheetEntryStatus.Forbidden
                };
            }

            // 3. Check the related project's status.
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

          
          

            // 4. Enforce the daily working hours limit.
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

            // 5. Retrieve the updated entry.
            var updatedEntry = await _timesheetEntryRepository
                .GetByIdAsync(entryId);

            if (updatedEntry == null)
            {
                throw new InvalidOperationException(
                    "The Timesheet Entry was updated but could not be retrieved.");
            }

            // 6. Return the updated response.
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

        public async Task<DeleteTimesheetEntryResult> DeleteAsync(
    int entryId,
    int userId,
    bool isAdmin)
        {
            // 1. Retrieve the existing Timesheet Entry.
            var existingEntry = await _timesheetEntryRepository
                .GetByIdAsync(entryId);

            if (existingEntry == null)
            {
                return new DeleteTimesheetEntryResult
                {
                    Status = DeleteTimesheetEntryStatus.NotFound
                };
            }

            // 2. Verify ownership.
            if (!isAdmin && existingEntry.UserId != userId)
            {
                return new DeleteTimesheetEntryResult
                {
                    Status = DeleteTimesheetEntryStatus.Forbidden
                };
            }

            // 3. Delete the Timesheet Entry.
            var deleted = await _timesheetEntryRepository
                .DeleteAsync(entryId);

            if (!deleted)
            {
                return new DeleteTimesheetEntryResult
                {
                    Status = DeleteTimesheetEntryStatus.NotFound
                };
            }

            // 4. Return success.
            return new DeleteTimesheetEntryResult
            {
                Status = DeleteTimesheetEntryStatus.Success
            };
        }
    }
    
}







    




