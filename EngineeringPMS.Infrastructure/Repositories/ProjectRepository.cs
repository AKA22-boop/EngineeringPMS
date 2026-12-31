using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Domain.Entities;
using EngineeringPMS.Domain.Enums;
using EngineeringPMS.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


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




    public async Task<DeleteProjectStatus> DeleteAsync(int projectId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectId);

        if (project == null)
        {
            return DeleteProjectStatus.NotFound;
        }

        _context.Projects.Remove(project);

        try
        {
            await _context.SaveChangesAsync();

            return DeleteProjectStatus.Success;
        }
        catch (DbUpdateException ex)
            when (ex.GetBaseException() is SqlException sqlException
                  && sqlException.Number == 547)
        {
            // Restore the entity state after the failed deletion.
            _context.Entry(project).State = EntityState.Unchanged;

            return DeleteProjectStatus.HasRelatedTimesheetEntries;
        }
    }

}



