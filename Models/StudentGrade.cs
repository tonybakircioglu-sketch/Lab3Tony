using System;
using System.Collections.Generic;

namespace Lab3Tony.Models;

public partial class StudentGrade
{
    public int Id { get; set; }

    public int GradeId { get; set; }

    public DateOnly GradingDate { get; set; }

    public int SubjectId { get; set; }

    public int TeacherEmployeeId { get; set; }

    public int StudentId { get; set; }

    public virtual GradeScale Grade { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;

    public virtual Employee TeacherEmployee { get; set; } = null!;
}
