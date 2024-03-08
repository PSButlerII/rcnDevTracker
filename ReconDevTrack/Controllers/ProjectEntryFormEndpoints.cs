using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
using ReconDevTrack.Data;
using ReconDevTrack.Models;
using Microsoft.AspNetCore.Builder;

namespace ReconDevTrack.Controllers;

public static class ProjectEntryFormEndpoints
{
    public static void MapProjectEntryFormEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/ProjectEntryForm").WithTags(nameof(ProjectEntryForm));

        group.MapGet("/", async (ReconDevTrackDbContext db) =>
        {
            return await db.ProjectLists.ToListAsync();
        })
        .WithName("GetAllProjectEntryForms")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<ProjectEntryForm>, NotFound>> (Guid projectid, ReconDevTrackDbContext db) =>
        {
            return await db.ProjectLists.AsNoTracking()
                .FirstOrDefaultAsync(model => model.ProjectId == projectid)
                is ProjectEntryForm model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetProjectEntryFormById")
        .WithOpenApi();

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (Guid projectid, ProjectEntryForm projectEntryForm, ReconDevTrackDbContext db) =>
        {
            var affected = await db.ProjectLists
                .Where(model => model.ProjectId == projectid)
                .ExecuteUpdateAsync(setters => setters
                  .SetProperty(m => m.UserId, projectEntryForm.UserId)
                  .SetProperty(m => m.ServiceId, projectEntryForm.ServiceId)
                  .SetProperty(m => m.ProjectId, projectEntryForm.ProjectId)
                  .SetProperty(m => m.ProjectName, projectEntryForm.ProjectName)
                  .SetProperty(m => m.ProjectDescription, projectEntryForm.ProjectDescription)
                  .SetProperty(m => m.ProjectType, projectEntryForm.ProjectType)
                  .SetProperty(m => m.ProjectPriority, projectEntryForm.ProjectPriority)
                  .SetProperty(m => m.ProjectStatus, projectEntryForm.ProjectStatus)
                  .SetProperty(m => m.ProjectOwner, projectEntryForm.ProjectOwner)
                  .SetProperty(m => m.ProjectManager, projectEntryForm.ProjectManager)
                  .SetProperty(m => m.ProjectDeveloper, projectEntryForm.ProjectDeveloper)
                  .SetProperty(m => m.ProjectCreatedBy, projectEntryForm.ProjectCreatedBy)
                  .SetProperty(m => m.ProjectTester, projectEntryForm.ProjectTester)
                  .SetProperty(m => m.ProjectCreatedDate, projectEntryForm.ProjectCreatedDate)
                  .SetProperty(m => m.ProjectModifiedBy, projectEntryForm.ProjectModifiedBy)
                  .SetProperty(m => m.ProjectModifiedDate, projectEntryForm.ProjectModifiedDate)
                  .SetProperty(m => m.ProjectStartDate, projectEntryForm.ProjectStartDate)
                  .SetProperty(m => m.ProjectEndDate, projectEntryForm.ProjectEndDate)
                  .SetProperty(m => m.ProjectDueDate, projectEntryForm.ProjectDueDate)
                  .SetProperty(m => m.ProjectNotes, projectEntryForm.ProjectNotes)
                );

            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateProjectEntryForm")
        .WithOpenApi();

        group.MapPost("/", async (ProjectEntryForm projectEntryForm, ReconDevTrackDbContext db) =>
        {
            db.ProjectLists.Add(projectEntryForm);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/ProjectEntryForm/{projectEntryForm.ProjectId}",projectEntryForm);
        })
        .WithName("CreateProjectEntryForm")
        .WithOpenApi();

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (Guid projectid, ReconDevTrackDbContext db) =>
        {
            var affected = await db.ProjectLists
                .Where(model => model.ProjectId == projectid)
                .ExecuteDeleteAsync();

            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteProjectEntryForm")
        .WithOpenApi();
    }
}
