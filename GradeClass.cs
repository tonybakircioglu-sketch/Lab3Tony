using Lab3Tony.Data;
using Lab3Tony.Lab3Tony;
using Lab3Tony.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3Tony
{
    internal class GradeClass
    {
        public static void SetGrade()
        {
            using var context = new Lab2Version2DBContext();
            var registrations = context.CourseRegistrations
    .Where(r => !r.IsCompleted && !r.StudentGrades.Any())
    .Include(r => r.Student)
    .Include(r => r.Subject)
    .OrderBy(r => r.Student.LastName)
    .ToList();
            if (registrations.Count == 0)
            {
                Console.WriteLine("Det finns inga pågående kursregistreringar utan betyg.");
                return;
            }

            for (int i = 0; i < registrations.Count; i++)
            {
                var registration = registrations[i];

                Console.WriteLine(
                    $"{i + 1}. {registration.Student.FirstName} " +
                    $"{registration.Student.LastName} – " +
                    $"{registration.Subject.SubjectName}");
            }
            int registrationChoice;

            while (true)
            {
                Console.WriteLine("Välj kursregistrering, eller skriv 0 för att avbryta:");

                if (!int.TryParse(Console.ReadLine(), out registrationChoice) ||
                    registrationChoice < 0 ||
                    registrationChoice > registrations.Count)
                {
                    Console.WriteLine("Ogiltigt val. Försök igen.");
                    continue;
                }

                if (registrationChoice == 0)
                    return;

                break;
            }

            var selectedRegistration = registrations[registrationChoice - 1];

            Console.WriteLine(
                $"Du valde {selectedRegistration.Student.FirstName} " +
                $"{selectedRegistration.Student.LastName} – " +
                $"{selectedRegistration.Subject.SubjectName}");


            var gradeOptions = context.GradeScales
     .OrderBy(grade => grade.GradeId)
     .ToList();

            for (int i = 0; i < gradeOptions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {gradeOptions[i].GradeName}");
            }
            // 1. Hämta pågående kursregistreringar utan betyg.
            // 2. Visa student och kurs med ett nummer.
            // 3. Låt användaren välja betyg från GradeScales.
            // 4. Låt användaren välja en lärare.
            // 5. Skapa StudentGrade och spara med try-catch.
        }
    }
}
