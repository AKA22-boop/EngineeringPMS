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
    }
}