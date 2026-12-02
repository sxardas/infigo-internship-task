using System.ComponentModel.DataAnnotations;

namespace infigo_internship_task.Service;

public static class ValidationService {

    public static void ValidateId(int id) {
        if (id <= 0) {
            throw new ValidationException("Id must be a positive int");
        }
    }

    public static void ValidateString(string? value, string field) {
        var trimmed = value?.Trim();

        if (string.IsNullOrEmpty(trimmed)) {
            throw new ValidationException($"{field} is required");
        }
    }
}