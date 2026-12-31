using Azure;
using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Application.Services;
using EngineeringPMS.Domain.Entities;
using EngineeringPMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenQA.Selenium.Remote;

namespace EngineeringPMS.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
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
    //Get All
    [HttpGet]
    public async Task<IActionResult> GetAllProjects()
    {
        var projects = await _projectRepository.GetAllAsync();
        return Ok(projects);
    }

    //Create
    [Authorize(Policy = "AdminOnly")]
    [HttpPost("Create")]
    public async Task<(CreateProjectStatus Status, CreateProjectResponseDto? Response)>
    CreateAsync(CreateProjectRequestDto request)
    {
        if (request.EndDate < request.StartDate)
        {
            return (CreateProjectStatus.InvalidDateRange, null);
        }

        var project = new Project
        {
            Name = request.ProjectName,
            Description = request.Description,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        await _projectRepository.AddAsync(project);

        var response = new CreateProjectResponseDto
        {
            ProjectNumber = project.ProjectName,
            ProjectName = project.Name,
            Description = project.Description,
            StartDate = project.StartDate,
            EndDate = project.EndDate
        };

        return (CreateProjectStatus.Success, response);
    }

    //PUT
    [Authorize(Policy = "AdminOnly")]
    [HttpPut("{projectNumber:int}")]
    public async Task<IActionResult> UpdateProject(
      int projectNumber,
      UpdateProjectRequestDto request)
    {
        var result = await _projectService.UpdateAsync(
            projectNumber,
            request);

        switch (result)
        {
            case UpdateProjectStatus.Success:
                return NoContent();

            case UpdateProjectStatus.NotFound:
                return NotFound();

            case UpdateProjectStatus.InvalidDateRange:
                return BadRequest("EndDate must be after or equal to StartDate.");

            default:
                return StatusCode(500);
        }
    }

    //Delete
    [Authorize(Policy = "AdminOnly")]
    [HttpDelete("{projectNumber:int}")]
    public async Task<IActionResult> DeleteProject(int ProjectNumber)
    {
        var result = await _projectService.DeleteAsync(ProjectNumber);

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