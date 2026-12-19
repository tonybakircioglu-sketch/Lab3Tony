using System;
using System.Collections.Generic;

namespace Lab3Tony.Models;

public partial class Role
{
    public int Id { get; set; }

    public string JobTitle { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
