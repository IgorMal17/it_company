using System;
using System.Collections.Generic;

namespace it_company.models;

public partial class Project
{
    public int Id { get; set; }

    public string ProjectName { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int FkStatus { get; set; }

    public DateOnly StartDate { get; set; }

    public int FkUser { get; set; }

    public virtual Status FkStatusNavigation { get; set; } = null!;

    public virtual User FkUserNavigation { get; set; } = null!;

    public virtual ICollection<ProjectsUser> ProjectsUsers { get; set; } = new List<ProjectsUser>();

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
