using System.ComponentModel.DataAnnotations;

namespace infigo_internship_task.Dtos;

public record TaskItemCreate(
    
    int ProjectId,
    
    [Required]
    [StringLength(200)]
    string Title,
    
    [Required]
    [StringLength(1000)]
    string Description,
    
    DateTime? DueDate,
    
    bool IsCompleted
    
);

public record TaskItemUpdate(
    
    [Required]
    [StringLength(200)]
    string Title,
    
    [Required]
    [StringLength(1000)]
    string Description,
    
    DateTime? DueDate,
    
    bool IsCompleted
    
);

public record TaskItemResponse(
    
    int Id,
    
    int ProjectId,
    
    string Title,
    
    string Description,
    
    DateTime? DueDate,
    
    bool IsCompleted,
    
    IReadOnlyList<ChecklistItemResponse> ChecklistItems
    
);