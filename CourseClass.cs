using Lab3Tony.Data;

namespace Lab3Tony
{
    internal class CourseClass
    {
        public static void ShowActiveCourses()
        {
            using var context = new Lab2Version2DBContext();

            var courses = context.Subjects
                .Where(course => course.IsActive)
                .OrderBy(course => course.SubjectName)
                .ToList();

            if (courses.Count == 0)
            {
                Console.WriteLine("Det finns inga aktiva kurser.");
                return;
            }

            Console.WriteLine("Aktiva kurser:");

            foreach (var course in courses)
            {
                Console.WriteLine(course.SubjectName);
            }
        }
    }
}
