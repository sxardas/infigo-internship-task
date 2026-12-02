using infigo_internship_task.Criteria;
using infigo_internship_task.Dtos;
using infigo_internship_task.Service;
using Microsoft.AspNetCore.Mvc;

namespace infigo_internship_task.Controllers;

public class TasksController(
    ProjectService projectService,
    TaskItemService taskService,
    ChecklistItemService checklistService) : Controller {

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] TaskItemCriteria criteria) {
        var tasks = await taskService.GetAll(criteria);

        ViewBag.Criteria = criteria;
        ViewBag.Projects = await projectService.GetAll(new ProjectCriteria());

        return View(tasks);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, [FromQuery] bool? isDone = null) {
        var task = await taskService.GetById(id);
        if (task is null) return NotFound();

        var checklistItems = await checklistService.GetAll(new ChecklistItemCriteria(
            TaskItemId: id,
            IsDone: isDone
        ));

        ViewBag.ChecklistItems = checklistItems;
        ViewBag.IsDoneFilter = isDone;
        ViewBag.NewChecklistItem = new ChecklistItemCreate(id, string.Empty, false);

        return View(task);
    }

    [HttpGet]
    public async Task<IActionResult> Create([FromQuery] int projectId) {
        var project = await projectService.GetById(projectId);
        if (project is null) return NotFound();

        return View(new TaskItemCreate(projectId, string.Empty, string.Empty, null, false));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskItemCreate dto) {
        if (!ModelState.IsValid) return View(dto);

        var createdId = await taskService.Create(dto);
        if (createdId is null) return NotFound();

        return RedirectToAction(nameof(Details), new { id = createdId });
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id) {
        var task = await taskService.GetById(id);
        if (task is null) return NotFound();

        ViewBag.TaskId = id;
        return View(new TaskItemUpdate(task.Title, task.Description, task.DueDate, task.IsCompleted));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, TaskItemUpdate dto) {
        if (!ModelState.IsValid) {
            ViewBag.TaskId = id;
            return View(dto);
        }

        var updated = await taskService.Update(id, dto);
        if (!updated) return NotFound();

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) {
        var task = await taskService.GetById(id);
        if (task is null) return NotFound();

        var deleted = await taskService.Delete(id);
        if (!deleted) return NotFound();

        return RedirectToAction(nameof(ProjectsController.Details), "Projects", new { id = task.ProjectId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddChecklistItem(
        int taskId,
        [Bind(Prefix = "NewChecklistItem")] ChecklistItemCreate dto) {
        var payload = dto with { TaskItemId = taskId };

        if (string.IsNullOrWhiteSpace(payload.Title)) {
            ModelState.AddModelError("NewChecklistItem.Title", "Title is required.");
        }

        if (!ModelState.IsValid) {
            var task = await taskService.GetById(taskId);
            if (task is null) return NotFound();

            ViewBag.ChecklistItems = await checklistService.GetAll(new ChecklistItemCriteria(TaskItemId: taskId));
            ViewBag.NewChecklistItem = payload;
            return View(nameof(Details), task);
        }

        var createdId = await checklistService.Create(payload);
        if (createdId is null) return NotFound();

        return RedirectToAction(nameof(Details), new { id = taskId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleChecklistItem(int taskId, int itemId) {
        var item = await checklistService.GetById(itemId);
        if (item is null || item.TaskItemId != taskId) return NotFound();

        var updated = await checklistService.Update(itemId, new ChecklistItemUpdate(item.Title, !item.IsDone));
        if (!updated) return NotFound();

        return RedirectToAction(nameof(Details), new { id = taskId });
    }

}
