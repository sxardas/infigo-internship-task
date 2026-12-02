using infigo_internship_task.Criteria;
using infigo_internship_task.Dtos;
using infigo_internship_task.Service;
using Microsoft.AspNetCore.Mvc;

namespace infigo_internship_task.Controllers;

public class ProjectsController(ProjectService projectService, TaskItemService taskService) : Controller {

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] ProjectCriteria criteria) {
        var projects = await projectService.GetAll(criteria);

        ViewBag.Criteria = criteria;
        return View(projects);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, [FromQuery] TaskItemCriteria criteria) {
        var project = await projectService.GetById(id);
        if (project is null) return NotFound();

        var taskCriteria = criteria with { ProjectId = id };

        ViewBag.Progress = await projectService.GetProgressSummary(id);
        ViewBag.Tasks = await taskService.GetAll(taskCriteria);
        ViewBag.Criteria = taskCriteria;

        return View(project);
    }

    [HttpGet]
    public IActionResult Create() {
        return View(new ProjectCreate(string.Empty, string.Empty));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectCreate dto) {
        if (!ModelState.IsValid) return View(dto);

        var id = await projectService.Create(dto);

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id) {
        var project = await projectService.GetById(id);
        if (project is null) return NotFound();

        ViewBag.ProjectId = id;
        return View(new ProjectUpdate(project.Name, project.Description));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, ProjectUpdate dto) {
        if (!ModelState.IsValid) {
            ViewBag.ProjectId = id;
            return View(dto);
        }

        var updated = await projectService.Update(id, dto);
        if (!updated) return NotFound();

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) {
        var deleted = await projectService.Delete(id);
        if (!deleted) return NotFound();

        return RedirectToAction(nameof(Index));
    }

}
