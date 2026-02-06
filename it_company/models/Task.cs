using System;
using System.Collections.Generic;

namespace it_company.models;

public partial class Task
{
    public int Id { get; set; }

    public string Task1 { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int FkStatus { get; set; }

    public int FkPriority { get; set; }

    public int FkProject { get; set; }

    public int FkUser { get; set; }

    public DateOnly CreationDate { get; set; }

    public DateOnly DueDate { get; set; }

    public virtual Priority FkPriorityNavigation { get; set; } = null!;

    public virtual Project FkProjectNavigation { get; set; } = null!;

    public virtual Status FkStatusNavigation { get; set; } = null!;

    public virtual User FkUserNavigation { get; set; } = null!;
}
