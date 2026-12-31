using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Domain.Entities;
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

        Task<IEnumerable<ALLProject>> GetAllAsync();

        Task UpdateAsync(Project project);


        Task<bool> DeleteAsync(int projectId);
    }
}
