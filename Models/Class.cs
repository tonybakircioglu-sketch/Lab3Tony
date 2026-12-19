using System;
using System.Collections.Generic;

namespace Lab3Tony.Models;

public partial class Class
{
    public int Id { get; set; }

    public string ClassName { get; set; } = null!;

    public int TeacherEmployeeId { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    public virtual Employee TeacherEmployee { get; set; } = null!;
}
