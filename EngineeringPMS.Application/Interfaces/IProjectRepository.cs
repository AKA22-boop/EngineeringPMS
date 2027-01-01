using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Domain.Entities;
using EngineeringPMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.Interfaces
{
    public interface IProjectRepository
    {
        Task<Project?> GetByIdAsync(int projectId);

        Task<int> AddAsync(Project project);

        Task<Project?> GetByProjectNumberAsync(int projectNumber);

        Task<IEnumerable<AllProjectsDto>> GetAllAsync();

        Task UpdateAsync(Project project);

        Task<DeleteProjectStatus> DeleteAsync(int projectNumber);
    }
}