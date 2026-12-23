using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EngineeringPMS.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class ProjectsController : ControllerBase
{
    // Dependency injection for the project repository
    private readonly IProjectRepository _projectRepository;

    public ProjectsController(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProjects()
    {
        var projects = await _projectRepository.GetAllAsync();

        return Ok(projects);
    }


    [HttpPost]
    public async Task<IActionResult> CreateProject(
    CreateProjectRequestDto request)
    {
        if (request.EndDate < request.StartDate)
        {
            return BadRequest("EndDate must be after StartDate.");
        }

        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        var projectId = await _projectRepository.AddAsync(project);

        return CreatedAtAction(
            nameof(GetAllProjects),
            new { id = projectId },
            project);
    }
}