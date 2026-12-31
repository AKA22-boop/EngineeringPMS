using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Infrastructure.Data;
using EngineeringPMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using EngineeringPMS.Application.DTOs;
using Microsoft.Data.SqlClient;


namespace EngineeringPMS.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _context;

    public ProjectRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Project?> GetByIdAsync(int projectId)
    {
        return await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectId);
    }

    public async Task<Project?> GetByProjectNumberAsync(int projectNumber)
    {
        return await _context.Projects
            .FirstOrDefaultAsync(p => p.ProjectNumber == projectNumber);
    }

    public async Task<int> AddAsync(Project project)
    {
        await _context.Projects.AddAsync(project);
        await _context.SaveChangesAsync();

        return project.Id;
    }



    public async Task<IEnumerable<ALLProject>> GetAllAsync()
    {
        return await _context.Projects
            .Select(p => new ALLProject
            {
                ProjectNumber = p.ProjectNumber,
                Name = p.Name,
                Description = p.Description,
                Status = p.Status,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();
    }

    public async Task UpdateAsync(Project project)
    {
        _context.Projects.Update(project);
        await _context.SaveChangesAsync();
    }



    public async Task<bool> DeleteAsync(int projectId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectId);

        if (project == null)
        {
            return false;
        }

        _context.Projects.Remove(project);

        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sqlException
                  && sqlException.Number == 547)
        {
            _context.Entry(project).State = EntityState.Unchanged;

            throw new InvalidOperationException(
                "Cannot delete this project because it has related TimesheetEntries.",
                ex);
        }
    }


}



