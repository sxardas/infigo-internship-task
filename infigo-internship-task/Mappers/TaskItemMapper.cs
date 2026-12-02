using infigo_internship_task.Dtos;
using infigo_internship_task.Models;

namespace infigo_internship_task.Mappers;

public static class TaskItemMapper {
    
    public static TaskItem ToModel(this TaskItemCreate dto) {
        ArgumentNullException.ThrowIfNull(dto);
        
        return new TaskItem(
            dto.ProjectId,
            dto.Title,
            dto.Description,
            dto.DueDate,
            dto.IsCompleted
        );
    }

    public static void Update(this TaskItem model, TaskItemUpdate dto) {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(dto);
        
        model.Update(
            dto.Title,
            dto.Description,
            dto.DueDate,
            dto.IsCompleted
        );
    }
    
    public static TaskItemResponse ToDto(this TaskItem model) {
        ArgumentNullException.ThrowIfNull(model);
        
        return new TaskItemResponse(
            model.Id,
            model.ProjectId,
            model.Title,
            model.Description,
            model.DueDate,
            model.IsCompleted,
            model.ChecklistItems.Select(c => c.ToDto()).ToList()
        );
    }

}