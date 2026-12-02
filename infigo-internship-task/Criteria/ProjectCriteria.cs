using System.ComponentModel.DataAnnotations;

namespace infigo_internship_task.Criteria;

public record ProjectCriteria(

    [StringLength(200)]
    string? Name = null
    
);