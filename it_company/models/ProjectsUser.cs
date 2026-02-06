using System;
using System.Collections.Generic;

namespace it_company.models;

public partial class ProjectsUser
{
    public int Id { get; set; }

    public int FkProject { get; set; }

    public int FkUser { get; set; }

    public int FkRole { get; set; }

    public virtual Project FkProjectNavigation { get; set; } = null!;

    public virtual RolesInTheProject FkRoleNavigation { get; set; } = null!;

    public virtual User FkUserNavigation { get; set; } = null!;
}
