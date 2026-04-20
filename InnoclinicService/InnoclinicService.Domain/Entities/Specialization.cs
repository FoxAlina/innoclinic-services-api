using InnoclinicService.Domain.Common;

namespace InnoclinicService.Domain.Entities;

public class Specialization : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;

}
