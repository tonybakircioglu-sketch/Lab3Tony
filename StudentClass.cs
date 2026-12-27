using Lab3Tony.Data;
using Lab3Tony.Models;
using System.Globalization;

namespace Lab3Tony
{
    using Azure.Core;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.IdentityModel.Tokens;
    using System;
    using System.Globalization;
    using System.Linq;

    namespace Lab3Tony
    {
        public static class StudentClass
        {
            public static void ShowClassList()
            {
                using var context = new Lab2Version2DBContext();

                var classes = context.Classes
                    .OrderBy(c => c.ClassName)
                    .ToList();

                if (classes.Count == 0)
                {
                    Console.WriteLine("Det finns inga klasser.");
                    return;
                }

                for (int i = 0; i < classes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {classes[i].ClassName}");

                }
                
            }

            public static void StudentOrderBy()
            {
                using var context = new Lab2Version2DBContext();
                Console.Clear();
                while (true)
                {
                    Console.WriteLine(
                        "\nSortera elever:\n" +
                        "1. Förnamn, stigande\n" +
                        "2. Efternamn, stigande\n" +
                        "3. Förnamn, fallande\n" +
                        "4. Efternamn, fallande\n" +
                        "0. Tillbaka");

                    Console.Write("Välj: ");
                    if (!int.TryParse(Console.ReadLine(), out int choice))
                    {
                        Console.WriteLine("Skriv ett nummer från 0 till 4.");
                        continue;
                    }
                    if (choice == 0)
                        return;

                    switch (choice)
                    {
                        case 1:
                            Console.Clear();
                            Console.WriteLine("Elever:\n");
                            PrintStudents(context.Students
                                .OrderBy(s => s.FirstName)
                                .ThenBy(s => s.LastName)
                                .ToList());
                            break;

                        case 2:
                            Console.Clear();
                            Console.WriteLine("Elever:\n");
                            PrintStudents(context.Students
                                .OrderBy(s => s.LastName)
                                .ThenBy(s => s.FirstName)
                                .ToList());
                            break;

                        case 3:
                            Console.Clear();
                            Console.WriteLine("Elever:\n");
                            PrintStudents(context.Students
                                .OrderByDescending(s => s.FirstName)
                                .ThenByDescending(s => s.LastName)
                                .ToList());
                            break;

                        case 4:
                            Console.Clear();
                            Console.WriteLine("Elever:\n");
                            PrintStudents(context.Students
                                .OrderByDescending(s => s.LastName)
                                .ThenByDescending(s => s.FirstName)
                                .ToList());
                            break;

                        default:
                            Console.Clear();
                            Console.WriteLine("Elever:\n");
                            Console.WriteLine("Ogiltigt menyval.");
                            break;

                    }

                }
            }

            public static void SearchStudentOrderByClass()
            {
                using var context = new Lab2Version2DBContext();

                var classes = context.Classes
                    .OrderBy(c => c.ClassName)
                    .ToList();

                if (classes.Count == 0)
                {
                    Console.WriteLine("Det finns inga klasser.");
                    return;
                }

                while (true)
                {
                    Console.WriteLine("\nVälj klass, eller skriv 0 för att gå tillbaka:");

                    for (int i = 0; i < classes.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {classes[i].ClassName}");
                    }
                    if (!int.TryParse(Console.ReadLine(), out int choice))
                    {
                        Console.WriteLine("Skriv ett av klassnumren som visas.");
                        continue;
                    }

                    if (choice == 0)
                        return;

                    if (choice < 1 || choice > classes.Count)
                    {
                        Console.WriteLine("Det klassnumret finns inte. Försök igen.");
                        continue;
                    }
                    Console.Clear();

                    var selectedClass = classes[choice - 1];

                    var students = context.Students
                        .Where(s => s.ClassId == selectedClass.Id)
                        .OrderBy(s => s.LastName)
                        .ThenBy(s => s.FirstName)
                        .ToList();

                    Console.WriteLine($"\nElever i klass {selectedClass.ClassName}:");
                    PrintStudents(students);

                    return;
                }
            }

            public static void AddStudents()
            {
                using var context = new Lab2Version2DBContext();

                Console.Clear();
                string? firstName = ReadRequiredText("Förnamn");
                if (firstName == null)
                    return;

                Console.Clear();
                string? lastName = ReadRequiredText("Efternamn");
                if (lastName == null)
                    return;

                Console.Clear();
                string personNum;
                while (true)
                {
                    Console.WriteLine(
                        "Ange personnummer med 12 siffror, eller skriv AVBRYT:");

                    string? input = Console.ReadLine()?.Trim();

                    if (IsCancel(input))
                        return;

                    bool isValidPersonNum =
                        input != null &&
                        input.Length == 12 &&
                        input.All(c => c >= '0' && c <= '9') &&
                        DateTime.TryParseExact(
                            input.Substring(0, 8),
                            "yyyyMMdd",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out _);

                    if (!isValidPersonNum)
                    {
                        Console.WriteLine(
                            "Personnumret ska ha 12 siffror och ett giltigt födelsedatum.");
                        continue;
                    }

                    if (context.Students.Any(s => s.PersonNum == input))
                    {
                        Console.WriteLine("Det personnumret finns redan.");
                        continue;
                    }

                    personNum = input;
                    break;
                }
                Console.Clear();

                var classes = context.Classes
                    .OrderBy(c => c.ClassName)
                    .ToList();

                if (classes.Count == 0)
                {
                    Console.WriteLine("Det finns inga klasser att välja.");
                    Console.Clear();
                    return;
                }

                int selectedClassId;

                while (true)
                {
                    Console.WriteLine("\nVälj klass, eller skriv 0 för att avbryta:");

                    for (int i = 0; i < classes.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {classes[i].ClassName}");
                    }

                    if (!int.TryParse(Console.ReadLine(), out int choice))
                    {
                        Console.WriteLine("Skriv ett av klassnumren som visas.");
                        continue;
                    }

                    if (choice == 0)
                        return;

                    if (choice < 1 || choice > classes.Count)
                    {
                        Console.WriteLine("Det klassnumret finns inte. Försök igen.");
                        continue;
                    }

                    selectedClassId = classes[choice - 1].Id;
                    break;
                }

                var newStudent = new Student
                {
                    FirstName = firstName,
                    LastName = lastName,
                    PersonNum = personNum,
                    ClassId = selectedClassId
                };

                context.Students.Add(newStudent);
                context.SaveChanges();

                Console.WriteLine("Eleven har sparats.");
            }

            private static string? ReadRequiredText(string label)
            {
                while (true)
                {
                    Console.WriteLine(
                        $"Ange {label}, eller skriv AVBRYT för att gå tillbaka:");

                    string? input = Console.ReadLine()?.Trim();

                    if (IsCancel(input))
                        return null;

                    if (!string.IsNullOrWhiteSpace(input))
                        return input;

                    Console.WriteLine($"{label} får inte vara tomt.");
                }
            }

            private static bool IsCancel(string? input)
            {
                return string.Equals(
                    input,
                    "AVBRYT",
                    StringComparison.OrdinalIgnoreCase);
            }

            private static void PrintStudents(
                System.Collections.Generic.IEnumerable<Student> students)
            {

                var studentList = students.ToList();

                if (studentList.Count == 0)
                {
                    Console.WriteLine("Inga elever hittades.");
                    return;
                }
                foreach (var student in studentList)
                {
                    Console.WriteLine(
                        $"{student.LastName}, {student.FirstName}\n\n");

                }

                Console.WriteLine("\nTryck Enter för att gå tillbaka till menyn.");
                Console.ReadLine();

                Console.Clear();
                return;
            }


            public static void StudentOverview()
            {
                using var context = new Lab2Version2DBContext();

                var students = context.Students
                    .Include(s => s.Class)
                    .Include(s => s.CourseRegistrations)
                        .ThenInclude(r => r.Subject)
                    .Include(s => s.CourseRegistrations)
                        .ThenInclude(r => r.StudentGrades)
                            .ThenInclude(g => g.Grade)
                    .ToList();
                Console.Clear();
                foreach (var student in students)
                {

                    Console.WriteLine();

                    Console.WriteLine(
                        $"{student.FirstName} {student.LastName}, klass {student.Class.ClassName}");

                    if (!student.CourseRegistrations.Any())
                    {
                        Console.WriteLine("Inga kursregistreringar.");
                    }
                    foreach (var registration in student.CourseRegistrations)
                    {
                        Console.WriteLine($"Kurs: {registration.Subject.SubjectName}");

                        string status = registration.IsCompleted
                            ? "Avslutad"
                            : "Pågående";

                        Console.WriteLine($"Status: {status}");

                        if (!registration.StudentGrades.Any())
                        {
                            Console.WriteLine("Betyg: Inget betyg ännu");
                        }
                        else
                        {
                            foreach (var grade in registration.StudentGrades)
                            {
                                Console.WriteLine($"Betyg: {grade.Grade.GradeName}");

                            }
                            
                        }
                       
                    }
                  
               
               }
                Console.WriteLine("\nTryck Enter för att gå tillbaka till menyn.");
                Console.ReadLine();

                Console.Clear();
                return;
            }
        }
    }
}


