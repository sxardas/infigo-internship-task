namespace infigo_internship_task.Models;

public class TaskItem {

    public int Id { get; set; }

    public int ProjectId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime? DueDate { get; set; }

    public bool IsCompleted { get; set; }

    public Project Project { get; set; } = null!;

    public ICollection<ChecklistItem> ChecklistItems { get; set; } = new List<ChecklistItem>();


    
    public TaskItem() {
        
    }

    public TaskItem(int projectId, string title, string description, DateTime? dueDate, bool isCompleted) {
        ProjectId = projectId;
        Update(title, description, dueDate, isCompleted);
    }

    public void Update(string title, string description, DateTime? dueDate, bool isCompleted) {
        Title = title;
        Description = description;
        DueDate = dueDate;
        IsCompleted = isCompleted;
    }
    
}