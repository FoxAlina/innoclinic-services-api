using InnoclinicService.Domain.Common;

namespace InnoclinicService.Domain.Entities;

public class Role : BaseEntity
{
    public string RoleName { get; set; }

    public List<UserRole> UserRoles { get; set; }
}
