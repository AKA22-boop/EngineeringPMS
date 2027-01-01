
using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Domain.Entities;
using EngineeringPMS.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace EngineeringPMS.Infrastructure.Repositories;

public class TimesheetEntryRepository : ITimesheetEntryRepository
{
    private readonly ApplicationDbContext _context;

    public TimesheetEntryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // 1. Read Operations
    // ==========================================

    public async Task<TimesheetEntry?> GetByIdAsync(int id)
    {
        return await _context.TimesheetEntries
            .Include(t => t.Project)
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);
    }


    // Get all entries for a specific user
    public async Task<IEnumerable<TimesheetEntry>> GetByUserIdAsync(
        int userId)
    {
        return await _context.TimesheetEntries
            .Include(t => t.User)
            .Include(t => t.Project)
            .Where(t => t.UserId == userId)
            .ToListAsync();
    }


    // Get all entries without pagination or filtering
    public async Task<IEnumerable<TimesheetEntry>> GetAllAsync()
    {
        return await _context.TimesheetEntries
            .Include(t => t.User)
            .Include(t => t.Project)
            .ToListAsync();
    }


    // Get filtered entries with pagination
    public async Task<IEnumerable<TimesheetEntry>> GetFilteredAsync(
        int pageNumber,
        int pageSize,
        int? projectNumber = null,
        DateOnly? startDate = null,
        DateOnly? endDate = null)
    {
        var query = _context.TimesheetEntries
            .Include(t => t.User)
            .Include(t => t.Project)
            .AsQueryable();

        if (projectNumber.HasValue)
        {
            query = query.Where(t =>
                t.Project.ProjectNumber == projectNumber.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(t =>
                t.WorkDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(t =>
                t.WorkDate <= endDate.Value);
        }

        return await query
            .OrderByDescending(t => t.WorkDate)
            .ThenByDescending(t => t.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }


    // Get filtered entries for a specific user with pagination
    public async Task<IEnumerable<TimesheetEntry>> GetFilteredByUserIdAsync(
        int userId,
        int pageNumber,
        int pageSize,
        int? projectNumber = null,
        DateOnly? startDate = null,
        DateOnly? endDate = null)
    {
        var query = _context.TimesheetEntries
            .Include(t => t.User)
            .Include(t => t.Project)
            .Where(t => t.UserId == userId)
            .AsQueryable();

        if (projectNumber.HasValue)
        {
            query = query.Where(t =>
                t.Project.ProjectNumber == projectNumber.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(t =>
                t.WorkDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(t =>
                t.WorkDate <= endDate.Value);
        }

        return await query
            .OrderByDescending(t => t.WorkDate)
            .ThenByDescending(t => t.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }


    // Get total hours for a user on a specific date
    public async Task<decimal> GetTotalHoursByUserAndDateAsync(
        int userId,
        DateOnly workDate,
        int? excludeEntryId = null)
    {
        var query = _context.TimesheetEntries
            .Where(t => t.UserId == userId && t.WorkDate == workDate);

        if (excludeEntryId.HasValue)
        {
            query = query.Where(t => t.Id != excludeEntryId.Value);
        }

        return await query.SumAsync(t => t.HoursWorked);
    }

    // ==========================================
    // 2. Create Operations
    // ==========================================

    public async Task AddAsync(TimesheetEntry timesheetEntry)
    {
        await _context.TimesheetEntries.AddAsync(timesheetEntry);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> TryAddWithinDailyHoursLimitAsync(
        TimesheetEntry timesheetEntry,
        decimal dailyLimit)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var resource =
                $"Timesheet:{timesheetEntry.UserId}:{timesheetEntry.WorkDate:yyyyMMdd}";

            var connection = _context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.Transaction = transaction.GetDbTransaction();

            command.CommandText = @"
                DECLARE @result int;

                EXEC @result = sys.sp_getapplock
                    @Resource = @resource,
                    @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction',
                    @LockTimeout = 10000;

                SELECT @result;
            ";

            var resourceParameter = command.CreateParameter();
            resourceParameter.ParameterName = "@resource";
            resourceParameter.Value = resource;
            resourceParameter.DbType = DbType.String;
            resourceParameter.Size = 255;

            command.Parameters.Add(resourceParameter);

            var lockResult = Convert.ToInt32(
                await command.ExecuteScalarAsync());

            if (lockResult < 0)
            {
                throw new TimeoutException(
                    $"Could not acquire daily hours lock. Result: {lockResult}");
            }

            var totalHours = await GetTotalHoursByUserAndDateAsync(
                timesheetEntry.UserId,
                timesheetEntry.WorkDate);

            if (totalHours + timesheetEntry.HoursWorked > dailyLimit)
            {
                await transaction.RollbackAsync();
                return false;
            }

            await _context.TimesheetEntries.AddAsync(timesheetEntry);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }


    // ==========================================
    // 3. Update Operations
    // ==========================================

    public async Task<bool> TryUpdateWithinDailyHoursLimitAsync(
        int entryId,
        decimal newHoursWorked,
        string? newDescription,
        decimal dailyLimit)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var existingEntry = await _context.TimesheetEntries
                .FirstOrDefaultAsync(t => t.Id == entryId);

            if (existingEntry == null)
            {
                await transaction.RollbackAsync();
                return false;
            }

            var resource =
                $"Timesheet:{existingEntry.UserId}:{existingEntry.WorkDate:yyyyMMdd}";

            var connection = _context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.Transaction = transaction.GetDbTransaction();

            command.CommandText = @"
                DECLARE @result int;

                EXEC @result = sys.sp_getapplock
                    @Resource = @resource,
                    @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction',
                    @LockTimeout = 10000;

                SELECT @result;
            ";

            var resourceParameter = command.CreateParameter();
            resourceParameter.ParameterName = "@resource";
            resourceParameter.Value = resource;
            resourceParameter.DbType = DbType.String;
            resourceParameter.Size = 255;

            command.Parameters.Add(resourceParameter);

            var lockResult = Convert.ToInt32(
                await command.ExecuteScalarAsync());

            if (lockResult < 0)
            {
                throw new TimeoutException(
                    $"Could not acquire daily hours lock. Result: {lockResult}");
            }

            var totalHours = await GetTotalHoursByUserAndDateAsync(
                existingEntry.UserId,
                existingEntry.WorkDate,
                existingEntry.Id);

            if (totalHours + newHoursWorked > dailyLimit)
            {
                await transaction.RollbackAsync();
                return false;
            }

            existingEntry.HoursWorked = newHoursWorked;
            existingEntry.Description = newDescription;
            existingEntry.LastUpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            if (_context.Database.CurrentTransaction != null)
            {
                await transaction.RollbackAsync();
            }

            throw;
        }
    }


    // ==========================================
    // 4. Delete Operations
    // ==========================================

    public async Task<bool> DeleteAsync(int id)
    {
        var entry = await _context.TimesheetEntries
            .FirstOrDefaultAsync(t => t.Id == id);

        if (entry == null)
        {
            return false;
        }

        _context.TimesheetEntries.Remove(entry);

        await _context.SaveChangesAsync();

        return true;
    }


    // ==========================================
    // 5. Reporting Operations
    // ==========================================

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
                t.Project.ProjectNumber,
                ProjectName = t.Project.Name
            })
            .Select(group => new MonthlyProjectHoursDto
            {
                ProjectNumber = group.Key.ProjectNumber,
                ProjectName = group.Key.ProjectName,
                TotalHours = group.Sum(t => t.HoursWorked)
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<MonthlyProjectHoursDto>>
    GetMonthlyProjectHoursByUserAsync(int userId, int year, int month)
    {
        var startDate = new DateOnly(year, month, 1);
        var endDate = startDate.AddMonths(1);

        return await _context.TimesheetEntries
            .Where(t => t.UserId == userId &&
                        t.WorkDate >= startDate &&
                        t.WorkDate < endDate)
            .GroupBy(t => new
            {
                t.Project.ProjectNumber,
                ProjectName = t.Project.Name
            })
            .Select(group => new MonthlyProjectHoursDto
            {
                ProjectNumber = group.Key.ProjectNumber,
                ProjectName = group.Key.ProjectName,
                TotalHours = group.Sum(t => t.HoursWorked)
            })
            .ToListAsync();
    }
}
