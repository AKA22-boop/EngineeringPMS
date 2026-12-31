using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;


namespace EngineeringPMS.Application.Services
{
    public class ProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<DeleteProjectStatus> DeleteAsync(int projectId)
        {
            return await _projectRepository.DeleteAsync(projectId);
        }
    
          public async Task<UpdateProjectStatus> UpdateAsync(
          int projectId,
          UpdateProjectRequestDto request)
          {
          var project = await _projectRepository.GetByIdAsync(projectId);

            if (project == null)
            {
                return UpdateProjectStatus.NotFound;
            }

            if (request.EndDate < request.StartDate)
            {
                return UpdateProjectStatus.InvalidDateRange;
            }

            project.Name = request.Name;
            project.Description = request.Description;
            project.StartDate = request.StartDate;
            project.EndDate = request.EndDate;

            await _projectRepository.UpdateAsync(project);

            return UpdateProjectStatus.Success;
        }
    } 
}
    