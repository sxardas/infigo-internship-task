using infigo_internship_task.Criteria;
using infigo_internship_task.Data;
using infigo_internship_task.Dtos;
using infigo_internship_task.Extensions;
using infigo_internship_task.Mappers;
using Microsoft.EntityFrameworkCore;

namespace infigo_internship_task.Service;

public class ProjectService(ApplicationDbContext context) {

    public async Task<List<ProjectResponse>> GetAll(ProjectCriteria? criteria = null) {
        var projects = await context.Projects
            .AsNoTracking()
            .Include(t => t.Tasks)
            .ThenInclude(c => c.ChecklistItems)
            .ApplyCriteria(criteria)
            .ToListAsync();

        return projects.Select(p => p.ToDto()).ToList();
    }

    public async Task<ProjectResponse?> GetById(int id) {
        if (id <= 0) return null;

        var project = await context.Projects
            .AsNoTracking()
            .Include(t => t.Tasks)
            .ThenInclude(c => c.ChecklistItems)
            .FirstOrDefaultAsync(p => p.Id == id);

        return project?.ToDto();
    }

    public async Task<ProjectProgressSummary?> GetProgressSummary(int projectId) {
        if (projectId <= 0) return null;

        var project = await context.Projects
            .AsNoTracking()
            .Include(p => p.Tasks)
            .ThenInclude(t => t.ChecklistItems)
            .FirstOrDefaultAsync(p => p.Id == projectId);

        if (project is null) return null;

        var totalTasks = project.Tasks.Count;
        var completedTasks = project.Tasks.Count(t => t.IsCompleted);
        var taskPercent = totalTasks == 0
            ? 0
            : Math.Round((double)completedTasks / totalTasks * 100, 1);

        var allChecklist = project.Tasks.SelectMany(t => t.ChecklistItems).ToList();
        var totalChecklist = allChecklist.Count;
        var completedChecklist = allChecklist.Count(c => c.IsDone);
        var checklistPercent = totalChecklist == 0
            ? 0
            : Math.Round((double)completedChecklist / totalChecklist * 100, 1);

        return new ProjectProgressSummary(
            totalTasks,
            completedTasks,
            taskPercent,
            totalChecklist,
            completedChecklist,
            checklistPercent
        );
    }

    public async Task<int> Create(ProjectCreate dto) {
        var project = dto.ToModel();

        context.Projects.Add(project);
        await context.SaveChangesAsync();

        return project.Id;
    }

    public async Task<bool> Update(int id, ProjectUpdate dto) {
        if (id <= 0) return false;

        var project = await context.Projects
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project is null) return false;

        project.Update(dto);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Delete(int id) {
        if (id <= 0) return false;

        var deleted = await context.Projects
            .Where(p => p.Id == id).ExecuteDeleteAsync();

        return deleted > 0;
    }

}