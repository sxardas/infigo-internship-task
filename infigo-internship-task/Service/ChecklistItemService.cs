using infigo_internship_task.Criteria;
using infigo_internship_task.Data;
using infigo_internship_task.Dtos;
using infigo_internship_task.Extensions;
using infigo_internship_task.Mappers;
using Microsoft.EntityFrameworkCore;

namespace infigo_internship_task.Service;

public class ChecklistItemService(ApplicationDbContext context) {

    public async Task<List<ChecklistItemResponse>> GetAll(ChecklistItemCriteria? criteria = null) {
        var checklistItems = await context.ChecklistItems
            .AsNoTracking()
            .ApplyCriteria(criteria)
            .OrderBy(c => c.Id)
            .ToListAsync();

        return checklistItems.Select(c => c.ToDto()).ToList();
    }

    public async Task<ChecklistItemResponse?> GetById(int id) {
        if (id <= 0) return null;

        var checklistItem = await context.ChecklistItems
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return checklistItem?.ToDto();
    }

    public async Task<int?> Create(ChecklistItemCreate dto) {
        if (dto.TaskItemId <= 0) return null;

        var taskItemExists = await context.TaskItems
            .AnyAsync(t => t.Id == dto.TaskItemId);

        if (!taskItemExists) return null;

        var checklistItem = dto.ToModel();

        context.ChecklistItems.Add(checklistItem);
        await context.SaveChangesAsync();

        return checklistItem.Id;
    }

    public async Task<bool> Update(int id, ChecklistItemUpdate dto) {
        if (id <= 0) return false;

        var checklistItem = await context.ChecklistItems
            .FirstOrDefaultAsync(c => c.Id == id);

        if (checklistItem is null) return false;

        checklistItem.Update(dto);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Delete(int id) {
        if (id <= 0) return false;

        var deleted = await context.ChecklistItems
            .Where(c => c.Id == id).ExecuteDeleteAsync();

        return deleted > 0;
    }

}