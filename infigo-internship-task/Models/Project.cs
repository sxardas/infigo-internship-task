namespace infigo_internship_task.Models;

public class Project {
    
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();


    
    public Project() {
        
    }

    public Project(string name, string description) {
        Update(name, description);
    }

    public void Update(string name, string description) {
        Name = name;
        Description = description;
    }
    
}