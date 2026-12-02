using System.ComponentModel.DataAnnotations;

namespace infigo_internship_task.Criteria;

public record TaskItemCriteria(

    int? ProjectId = null,
    
    [StringLength(200)]
    string? TitleContains = null,

    bool? IsCompleted = null,

    DateTime? DueBefore = null

);