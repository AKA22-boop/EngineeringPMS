using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.Interfaces
{
    public interface ITimesheetEntryRepository
    {
        Task <TimesheetEntry?> GetByIdAsync(int Id);

        Task< IEnumerable<TimesheetEntry>> GetByUserIdAsync(int userId);

        Task<IEnumerable<TimesheetEntry>> GetAllAsync();

        Task AddAsync(TimesheetEntry timesheetEntry);

       

        Task<bool> TryUpdateWithinDailyHoursLimitAsync(
         int entryId,
        decimal newHoursWorked,
        string? newDescription,
         decimal dailyLimit);

        Task<IEnumerable<MonthlyProjectHoursDto>> GetMonthlyProjectHoursAsync(int year, int month);


        Task<decimal> GetTotalHoursByUserAndDateAsync(
        int userId,
        DateOnly workDate,
        int? excludeEntryId = null);

        Task<bool> TryAddWithinDailyHoursLimitAsync(
        TimesheetEntry timesheetEntry,
        decimal dailyLimit);


        Task<bool> DeleteAsync(int id);

        Task SaveChangesAsync();

    }
}
