using System.ComponentModel.DataAnnotations;

namespace infigo_internship_task.Dtos;

public record ChecklistItemCreate(
    
    int TaskItemId,
    
    [Required]
    [StringLength(200)]
    string Title,
    
    bool IsDone
    
);

public record ChecklistItemUpdate(
    
    [Required]
    [StringLength(200)]
    string Title,
    
    bool IsDone
    
);

public record ChecklistItemResponse(
    
    int Id,
    
    int TaskItemId,
    
    [Required]
    [StringLength(200)]
    string Title,
    
    bool IsDone
    
);