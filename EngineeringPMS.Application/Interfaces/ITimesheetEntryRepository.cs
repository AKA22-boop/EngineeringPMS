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

        Task<int> AddAsync(TimesheetEntry timesheetEntry);
        
        Task UpdateAsync(TimesheetEntry timesheetEntry);

        Task<IEnumerable<MonthlyProjectHoursDto>> GetMonthlyProjectHoursAsync(int year, int month);

    }
}
