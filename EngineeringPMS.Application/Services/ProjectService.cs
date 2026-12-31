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

        public async Task<(
    CreateProjectStatus Status,
    CreateProjectResponseDto? Response)> CreateAsync(
        CreateProjectRequestDto request)
        {
            if (request.EndDate < request.StartDate)
            {
                return (CreateProjectStatus.InvalidDateRange, null);
            }

            var project = new Project
            {
                Name = request.Name,
                Description = request.Description,
                StartDate = request.StartDate,
                EndDate = request.EndDate
            };

            await _projectRepository.AddAsync(project);

            var response = new CreateProjectResponseDto
            {
                ProjectNumber = project.ProjectNumber,
                ProjectName = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                EndDate = project.EndDate
            };

            return (CreateProjectStatus.Success, response);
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
    