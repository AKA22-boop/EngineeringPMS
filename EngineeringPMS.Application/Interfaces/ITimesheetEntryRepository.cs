using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.Interfaces
{
    public interface ITimesheetEntryRepository
    {
        // Get Operations
        Task<TimesheetEntry?> GetByIdAsync(int id);

        Task<IEnumerable<TimesheetEntry>> GetByUserIdAsync(int userId);

        Task<IEnumerable<TimesheetEntry>> GetAllAsync();

        // Filter & Pagination Operations
        Task<IEnumerable<TimesheetEntry>> GetFilteredAsync(
            int pageNumber,
            int pageSize,
            int? projectNumber = null,
            DateOnly? startDate = null,
            DateOnly? endDate = null);

        Task<IEnumerable<TimesheetEntry>> GetFilteredByUserIdAsync(
            int userId,
            int pageNumber,
            int pageSize,
            int? projectNumber = null,
            DateOnly? startDate = null,
            DateOnly? endDate = null);


        // Create Operations
        Task AddAsync(TimesheetEntry timesheetEntry);

        Task<bool> TryAddWithinDailyHoursLimitAsync(
            TimesheetEntry timesheetEntry,
            decimal dailyLimit);


        // Update Operations
        Task<bool> TryUpdateWithinDailyHoursLimitAsync(
            int entryId,
            decimal newHoursWorked,
            string? newDescription,
            decimal dailyLimit);


        // Delete Operations
        Task<bool> DeleteAsync(int id);


        // Reporting Operations
        Task<IEnumerable<MonthlyProjectHoursDto>> GetMonthlyProjectHoursAsync(
            int year,
            int month);
        Task<IEnumerable<MonthlyProjectHoursDto>>GetMonthlyProjectHoursByUserAsync(
            int userId,
            int year,
            int month);


        // Utility Operations
        Task<decimal> GetTotalHoursByUserAndDateAsync(
            int userId,
            DateOnly workDate,
            int? excludeEntryId = null);

        Task SaveChangesAsync();
    }
}
