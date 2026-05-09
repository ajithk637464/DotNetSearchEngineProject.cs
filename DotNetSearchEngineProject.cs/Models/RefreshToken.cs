using System;
using System.Collections.Generic;

namespace DotNetSearchEngineProject.cs.Models;

public partial class RefreshToken
{
    public int Id { get; set; }

    public Guid UserGuid { get; set; }

    public string Token { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public DateTime Created { get; set; }

    public DateTime? RevokedAt { get; set; }

    public string? CreatedByIp { get; set; }

    public string? RevokedByIp { get; set; }

    public string? ReplacedByToken { get; set; }

    public virtual User User { get; set; } = null!;
}
