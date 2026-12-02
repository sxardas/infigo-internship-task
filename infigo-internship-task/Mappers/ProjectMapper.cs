using infigo_internship_task.Dtos;
using infigo_internship_task.Models;

namespace infigo_internship_task.Mappers;

public static class ProjectMapper {
    
    public static Project ToModel(this ProjectCreate dto) {
        ArgumentNullException.ThrowIfNull(dto);
        
        return new Project(
            dto.Name,
            dto.Description
        );
    }
    
    public static void Update(this Project model, ProjectUpdate dto) {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(dto);

        model.Update(
            dto.Name,
            dto.Description
        );
    }

    public static ProjectResponse ToDto(this Project model) {
        ArgumentNullException.ThrowIfNull(model);
        
        return new ProjectResponse(
            model.Id,
            model.Name,
            model.Description,
            model.Tasks.Select(t => t.ToDto()).ToList()
        );
    }
    
}