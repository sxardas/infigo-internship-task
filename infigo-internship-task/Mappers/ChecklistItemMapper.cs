using infigo_internship_task.Dtos;
using infigo_internship_task.Models;

namespace infigo_internship_task.Mappers;

public static class ChecklistItemMapper {
    
    public static ChecklistItem ToModel(this ChecklistItemCreate dto) {
        ArgumentNullException.ThrowIfNull(dto);

        return new ChecklistItem(
            dto.TaskItemId,
            dto.Title,
            dto.IsDone
        );
    }
    
    public static void Update(this ChecklistItem model, ChecklistItemUpdate dto) {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(dto);

        model.Update(
            dto.Title,
            dto.IsDone
        );
    }

    public static ChecklistItemResponse ToDto(this ChecklistItem model) {
        ArgumentNullException.ThrowIfNull(model);

        return new ChecklistItemResponse(
            model.Id,
            model.TaskItemId,
            model.Title,
            model.IsDone
        );
    }
    
}