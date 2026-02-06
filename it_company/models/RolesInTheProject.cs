using System;
using System.Collections.Generic;

namespace it_company.models;

public partial class RolesInTheProject
{
    public int Id { get; set; }

    public string RoleInProject { get; set; } = null!;

    public virtual ICollection<ProjectsUser> ProjectsUsers { get; set; } = new List<ProjectsUser>();
}
