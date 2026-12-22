using System;
using System.Collections.Generic;

namespace Lab3Tony.Models;

public partial class CourseRegistration
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int SubjectId { get; set; }

    public bool IsCompleted { get; set; }

    public virtual Student Student { get; set; } = null!;

    public virtual ICollection<StudentGrade> StudentGrades { get; set; } = new List<StudentGrade>();

    public virtual Subject Subject { get; set; } = null!;
}
