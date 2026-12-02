using infigo_internship_task.Criteria;
using infigo_internship_task.Models;

namespace infigo_internship_task.Extensions;

public static class QueryableCriteriaExtensions {

    public static IQueryable<Project> ApplyCriteria(this IQueryable<Project> query, ProjectCriteria? criteria) {
        if (criteria is null) return query;

        if (!string.IsNullOrWhiteSpace(criteria.Name)) {
            var name = criteria.Name.Trim();
            query = query.Where(p => p.Name.Contains(name));
        }

        return query;
    }

    public static IQueryable<TaskItem> ApplyCriteria(this IQueryable<TaskItem> query, TaskItemCriteria? criteria) {
        if (criteria is null) return query;

        if (criteria.ProjectId is not null) {
            query = query.Where(t => t.ProjectId == criteria.ProjectId);
        }

        if (criteria.IsCompleted is not null) {
            query = query.Where(t => t.IsCompleted == criteria.IsCompleted);
        }

        if (criteria.DueBefore is not null) {
            query = query.Where(t => t.DueDate <= criteria.DueBefore);
        }

        if (!string.IsNullOrWhiteSpace(criteria.TitleContains)) {
            var title = criteria.TitleContains.Trim();
            query = query.Where(t => t.Title.Contains(title));
        }

        return query;
    }

    public static IQueryable<ChecklistItem> ApplyCriteria(this IQueryable<ChecklistItem> query, ChecklistItemCriteria? criteria) {
        if (criteria is null) return query;

        if (criteria.TaskItemId is not null) {
            query = query.Where(c => c.TaskItemId == criteria.TaskItemId);
        }

        if (criteria.IsDone is not null) {
            query = query.Where(c => c.IsDone == criteria.IsDone);
        }

        return query;
    }

}