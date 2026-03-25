using System;
using System.Collections.Generic;

namespace demobar.Models;

public partial class User
{
    public int UserId { get; set; }

    public int? UserRole { get; set; }

    public string? UserFio { get; set; }

    public string? UserLogin { get; set; }

    public string? UserPassword { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Role? UserRoleNavigation { get; set; }
}
