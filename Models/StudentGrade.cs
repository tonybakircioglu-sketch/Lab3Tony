using System;
using System.Collections.Generic;

namespace Lab3Tony.Models;

public partial class StudentGrade
{
    public int Id { get; set; }

    public int GradeId { get; set; }

    public DateOnly GradingDate { get; set; }

    public int TeacherEmployeeId { get; set; }

    public int CourseRegistrationId { get; set; }

    public virtual CourseRegistration CourseRegistration { get; set; } = null!;

    public virtual GradeScale Grade { get; set; } = null!;

    public virtual Employee TeacherEmployee { get; set; } = null!;
}
