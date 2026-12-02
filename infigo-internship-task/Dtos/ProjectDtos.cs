using System.ComponentModel.DataAnnotations;

namespace infigo_internship_task.Dtos;

public record ProjectCreate(
    
    [Required]
    [StringLength(200)]
    string Name,
    
    [Required]
    [StringLength(1000)]
    string Description
    
);

public record ProjectUpdate(
    
    [Required]
    [StringLength(200)]
    string Name,
    
    [Required]
    [StringLength(1000)]
    string Description

);

public record ProjectResponse(

    int Id,
    
    string Name,
    
    string Description,
    
    IReadOnlyList<TaskItemResponse> Tasks
    
);

public record ProjectProgressSummary(
    
    int TotalTasks,
    
    int CompletedTasks,
    
    double CompletedTasksPercentage,
    
    int TotalChecklistItems,
    
    int CompletedChecklistItems,
    
    double CompletedChecklistItemsPercentage
    
);