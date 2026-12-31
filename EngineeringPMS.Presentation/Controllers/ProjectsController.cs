using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Application.Services;
using EngineeringPMS.Domain.Entities;
using EngineeringPMS.Domain.Enums;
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
    public readonly ProjectService _projectService;

    public ProjectsController(
    IProjectRepository projectRepository,
    ProjectService projectService)
    {
        _projectRepository = projectRepository;
        _projectService = projectService;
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


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var result = await _projectService.DeleteAsync(id);

        switch (result)
        {
            case DeleteProjectStatus.Success:
                return NoContent();

            case DeleteProjectStatus.NotFound:
                return NotFound();

            case DeleteProjectStatus.HasRelatedTimesheetEntries:
                return Conflict(new
                {
                    Message = "Cannot delete this project because it has related TimesheetEntries."
                });

            default:
                return StatusCode(500);
        }

    }
}