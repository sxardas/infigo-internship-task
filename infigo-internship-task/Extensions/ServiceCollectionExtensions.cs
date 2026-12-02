using infigo_internship_task.Service;

namespace infigo_internship_task.Extensions;

public static class ServiceCollectionExtensions {

    public static IServiceCollection AddServices(this IServiceCollection services) {
        services.AddScoped<ProjectService>();
        services.AddScoped<TaskItemService>();
        services.AddScoped<ChecklistItemService>();

        return services;
    }

}