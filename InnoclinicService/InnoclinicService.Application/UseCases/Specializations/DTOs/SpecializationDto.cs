namespace InnoclinicService.Application.UseCases.Specializations.DTOs;

public record SpecializationDto
(
    Guid Id,
    string Name,
    string? Description
);
