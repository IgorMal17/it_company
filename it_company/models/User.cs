using System;
using System.Collections.Generic;

namespace it_company.models;

public partial class User
{
    public int Id { get; set; }

    public int FkRole { get; set; }

    public string Email { get; set; } = null!;

    public string? Password { get; set; }

    public string? FullName { get; set; }

    public virtual Role FkRoleNavigation { get; set; } = null!;

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<ProjectsUser> ProjectsUsers { get; set; } = new List<ProjectsUser>();

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
