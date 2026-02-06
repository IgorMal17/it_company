using System;
using System.Collections.Generic;

namespace it_company.models;

public partial class Priority
{
    public int Id { get; set; }

    public string Priority1 { get; set; } = null!;

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
