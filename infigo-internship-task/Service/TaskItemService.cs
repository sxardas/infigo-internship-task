using infigo_internship_task.Criteria;
using infigo_internship_task.Data;
using infigo_internship_task.Dtos;
using infigo_internship_task.Extensions;
using infigo_internship_task.Mappers;
using Microsoft.EntityFrameworkCore;

namespace infigo_internship_task.Service;

public class TaskItemService(ApplicationDbContext context) {

    public async Task<List<TaskItemResponse>> GetAll(TaskItemCriteria? criteria = null) {
        var taskItems = await context.TaskItems
            .AsNoTracking()
            .Include(c => c.ChecklistItems)
            .ApplyCriteria(criteria)
            .OrderBy(t => t.Id)
            .ToListAsync();

        return taskItems.Select(t => t.ToDto()).ToList();
    }

    public async Task<TaskItemResponse?> GetById(int id) {
        if (id <= 0) return null;

        var taskItem = await context.TaskItems
            .AsNoTracking()
            .Include(c => c.ChecklistItems)
            .FirstOrDefaultAsync(t => t.Id == id);

        return taskItem?.ToDto();
    }

    public async Task<int?> Create(TaskItemCreate dto) {
        if (dto.ProjectId <= 0) return null;

        var projectExists = await context.Projects
            .AnyAsync(p => p.Id == dto.ProjectId);

        if (!projectExists) return null;

        var taskItem = dto.ToModel();

        context.TaskItems.Add(taskItem);
        await context.SaveChangesAsync();

        return taskItem.Id;
    }

    public async Task<bool> Update(int id, TaskItemUpdate dto) {
        if (id <= 0) return false;

        var taskItem = await context.TaskItems
            .FirstOrDefaultAsync(t => t.Id == id);

        if (taskItem is null) return false;

        taskItem.Update(dto);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Delete(int id) {
        if (id <= 0) return false;

        var deleted = await context.TaskItems
            .Where(t => t.Id == id).ExecuteDeleteAsync();

        return deleted > 0;
    }

}