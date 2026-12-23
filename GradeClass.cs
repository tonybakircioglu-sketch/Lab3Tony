using Lab3Tony.Data;
using Lab3Tony.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab3Tony
{
    internal class GradeClass
    {
        public static void SetGrade()
        {
            using var context = new Lab2Version2DBContext();

            //Visa aktiva kurser och studenter 

            var registrations = context.CourseRegistrations
    .Where(r => !r.IsCompleted && !r.StudentGrades.Any())
    .Include(r => r.Student)
    .Include(r => r.Subject)
    .OrderBy(r => r.Student.LastName)
    .ToList();
            Console.Clear();
            if (registrations.Count == 0)
            {
                Console.WriteLine("--------------------------------------------------------------------" +
                    "\nDet finns inga pågående kursregistreringar utan betyg.\n");
                return;
            }

            for (int i = 0; i < registrations.Count; i++)
            {
                var registration = registrations[i];

                Console.WriteLine(
                    $"{i + 1}. {registration.Student.FirstName} " +
                    $"{registration.Student.LastName} – " +
                    $"{registration.Subject.SubjectName}\n");
            }
            int registrationChoice;

            while (true)
            {
                Console.WriteLine("--------------------------------------------------------------------" +
                    "\nVälj kursregistrering, eller skriv 0 för att avbryta:");

                if (!int.TryParse(Console.ReadLine(), out registrationChoice) ||
                    registrationChoice < 0 ||
                    registrationChoice > registrations.Count)
                {
                    Console.WriteLine("--------------------------------------------------------------------" +
                        "\nOgiltigt val. Försök igen.");
                    continue;
                }

                if (registrationChoice == 0)
                    return;

                break;
            }
            Console.Clear();
            //Grade choice/registration

            var selectedRegistration = registrations[registrationChoice - 1];

            Console.WriteLine(
                    $"Du valde: {selectedRegistration.Student.FirstName} " +
                    $"{selectedRegistration.Student.LastName} \n– " +
                    $"{selectedRegistration.Subject.SubjectName}.\n\n");
            Console.WriteLine("--------------------------------------------------------------------" +
                    "\nVälj betyg, eller skriv 0 för att avbryta:\n" +
                    "--------------------------------------------------------------------");
            var gradeOptions = context.GradeScales
               .OrderBy(grade => grade.GradeId)
               .ToList();

            for (int i = 0; i < gradeOptions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {gradeOptions[i].GradeName}");
            }

            if (gradeOptions.Count == 0)
            {
                Console.WriteLine("--------------------------------------------------------------------" +
                    "\nDet finns inga betyg att välja.");
                return;
            }

            int selectedGradeId;

            while (true)
            {


                if (!int.TryParse(Console.ReadLine(), out int gradeChoice) ||
                    gradeChoice < 0 ||
                    gradeChoice > gradeOptions.Count)
                {
                    Console.WriteLine("--------------------------------------------------------------------" +
                        "\nOgiltigt val! Försök igen.");
                    continue;
                }

                if (gradeChoice == 0)
                    return;

                selectedGradeId = gradeOptions[gradeChoice - 1].GradeId;
                break;
            }
            Console.Clear();

            //Pick teacher
            var teachers = context.Employees
               .Where(employee => employee.Roles.Any(role => role.JobTitle == "Lärare"))
               .OrderBy(employee => employee.LastName)
               .ThenBy(employee => employee.FirstName)
               .ToList();
            if (teachers.Count == 0)
            {
                Console.WriteLine("--------------------------------------------------------------------" +
                    "\nDet finns inga lärare att välja.");
                return;
            }
            Console.WriteLine("--------------------------------------------------------------------" +
                    "\nVälj lärare, eller skriv 0 för att avbryta:\n" +
                    "--------------------------------------------------------------------");
            for (int i = 0; i < teachers.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {teachers[i].FirstName} {teachers[i].LastName}");
            }
            int selectedTeacherId;

            while (true)
            {


                if (!int.TryParse(Console.ReadLine(), out int teacherChoice) ||
                    teacherChoice < 0 ||
                    teacherChoice > teachers.Count)
                {
                    Console.WriteLine("--------------------------------------------------------------------" +
                        "\nOgiltigt val. Försök igen.");
                    continue;
                }

                if (teacherChoice == 0)
                    return;

                selectedTeacherId = teachers[teacherChoice - 1].Id;
                break;
            }
            Console.Clear();

            // create and save grade 
            var newGrade = new StudentGrade
            {
                CourseRegistrationId = selectedRegistration.Id,
                GradeId = selectedGradeId,
                TeacherEmployeeId = selectedTeacherId,
                GradingDate = DateOnly.FromDateTime(DateTime.Today)
            };

            try
            {
                context.StudentGrades.Add(newGrade);

                selectedRegistration.IsCompleted = true;

                context.SaveChanges();

                Console.WriteLine("--------------------------------------------------------------------\n" +
                    "Betyget sparades och kursregistreringen avslutades.\n");
            }
            catch (DbUpdateException)
            {
                Console.WriteLine("--------------------------------------------------------------------\n" +
                    "Betyget kunde inte sparas i databasen.\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--------------------------------------------------------------------\n" +
                    $"Ett oväntat fel uppstod: {ex.Message}\n");
            }

            Console.WriteLine("\nTryck enter för att avsluta:");
            Console.ReadLine();
            Console.Clear();
        }
    }
}

