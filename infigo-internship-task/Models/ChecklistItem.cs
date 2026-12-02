namespace infigo_internship_task.Models;

public class ChecklistItem {

    public int Id { get; set; }

    public int TaskItemId { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool IsDone { get; set; }

    public TaskItem TaskItem { get; set; } = null!;


    
    public ChecklistItem() {
        
    }

    public ChecklistItem(int taskItemId, string title, bool isDone) {
        TaskItemId = taskItemId;
        Update(title, isDone);
    }

    public void Update(string title, bool isDone) {
        Title = title;
        IsDone = isDone;
    }
    
}