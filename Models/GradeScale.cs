using System;
using System.Collections.Generic;

namespace Lab3Tony.Models;

public partial class GradeScale
{
    public int GradeId { get; set; }

    public string GradeName { get; set; } = null!;

    public virtual ICollection<StudentGrade> StudentGrades { get; set; } = new List<StudentGrade>();
}
