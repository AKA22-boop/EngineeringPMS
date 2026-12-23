
using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Domain.Entities;
using EngineeringPMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EngineeringPMS.Infrastructure.Repositories;

public class TimesheetEntryRepository : ITimesheetEntryRepository
{
    private readonly ApplicationDbContext _context;

    public TimesheetEntryRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<TimesheetEntry?> GetByIdAsync(int id)
    {
        return await _context.TimesheetEntries
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<TimesheetEntry>> GetByUserIdAsync(int userId)
    {
        return await _context.TimesheetEntries
            .Include(t => t.Project)
            .Where(t => t.UserId == userId)
            .ToListAsync();
    }
    public async Task<int> AddAsync(TimesheetEntry timesheetEntry)
    {
        try
        {
            await _context.TimesheetEntries.AddAsync(timesheetEntry);
            await _context.SaveChangesAsync();

            return timesheetEntry.Id;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                ex.GetBaseException().Message);

            throw;
        }
    }


    public async Task UpdateAsync(TimesheetEntry timesheetEntry)
    {
        timesheetEntry.LastUpdatedAt = DateTime.UtcNow;

        _context.TimesheetEntries.Update(timesheetEntry);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<MonthlyProjectHoursDto>>
        GetMonthlyProjectHoursAsync(int year, int month)
    {
        var startDate = new DateOnly(year, month, 1);
        var endDate = startDate.AddMonths(1);

        return await _context.TimesheetEntries
            .Where(t => t.WorkDate >= startDate &&
                        t.WorkDate < endDate)
            .GroupBy(t => new
            {
                t.ProjectId,
                ProjectName = t.Project.Name
            })
            .Select(group => new MonthlyProjectHoursDto
            {
                ProjectId = group.Key.ProjectId,
                ProjectName = group.Key.ProjectName,
                TotalHours = group.Sum(t => t.HoursWorked)
            })
            .ToListAsync();
    }
}
