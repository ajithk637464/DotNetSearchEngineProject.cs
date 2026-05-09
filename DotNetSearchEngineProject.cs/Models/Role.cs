using System;
using System.Collections.Generic;

namespace DotNetSearchEngineProject.cs.Models;

public partial class Role
{
    public int RoleId { get; set; }

    public Guid RoleGuid { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime Created { get; set; }

    public DateTime? Updated { get; set; }

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
