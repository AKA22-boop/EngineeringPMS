using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Domain.Entities;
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
        
        public async Task<CreateProjectResponseDto> CreateAsync(
    CreateProjectRequestDto request)
        {
            if (request.EndDate < request.StartDate)
            {
                throw new ArgumentException(
                    "EndDate must be after or equal to StartDate.");
            }

            var project = new Project
            {
                Name = request.ProjectName,
                Description = request.Description,
                StartDate = request.StartDate,
                EndDate = request.EndDate
            };

            await _projectRepository.AddAsync(project);

            return new CreateProjectResponseDto
            {
                ProjectNumber = project.ProjectNumber,
                ProjectName = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                EndDate = project.EndDate
            };
        }



        public async Task<UpdateProjectStatus> UpdateAsync(
        int projectNumber,
        UpdateProjectRequestDto request)
        {
            var project = await _projectRepository.GetByProjectNumberAsync(projectNumber);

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

        public async Task<DeleteProjectStatus> DeleteAsync(int projectNumber)
        {
            return await _projectRepository.DeleteAsync(projectNumber);
        }

    }
}
    