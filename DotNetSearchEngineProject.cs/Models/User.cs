using System;
using System.Collections.Generic;

namespace DotNetSearchEngineProject.cs.Models;

public partial class User
{
    public int UserId { get; set; }

    public Guid UserGuid { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public DateTime? LastLoginTime { get; set; }

    public bool IsActive { get; set; }

    public DateTime Created { get; set; }

    public DateTime? Updated { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Country { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
