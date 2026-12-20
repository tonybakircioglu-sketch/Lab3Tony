using Lab3Tony.Data;
using Lab3Tony.Models;
using System.Globalization;

namespace Lab3Tony
{
    public class StudentClass
    {
        public static void AddStudents() // ADD STUDENTS 
        {
            using var context = new Lab2Version2DBContext();

            Console.WriteLine("Lägg till elever :");
            Console.Clear();

            Console.WriteLine("Ange förnamn:");
            var firstName = Console.ReadLine();
            Console.Clear();

            Console.WriteLine("Ange efternamn:");
            var lastName = Console.ReadLine();
            Console.Clear();

            string personNum;
            while (true)
            {
                Console.WriteLine("Ange personnummer (12 siffror):");
                var input = Console.ReadLine();
                var containsOnlyDigits = input != null && input.Length == 12;

                if (containsOnlyDigits)
                {
                    foreach (var character in input)
                    {
                        if (character < '0' || character > '9')
                        {
                            containsOnlyDigits = false;
                            break;
                        }
                    }
                }

                if (input != null && containsOnlyDigits && DateTime.TryParseExact(
                    input.Substring(0, 8),
                    "yyyyMMdd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var birthDate) && birthDate.Year <= 2019)
                {
                    personNum = input;
                    break;
                }

                Console.WriteLine("Ogiltigt personnummer. Ange 12 siffror med ett giltigt födelsedatum från 2019 eller tidigare.");
            }
            Console.Clear();

            int? classId = null;

            while (classId == null)
            {
                Console.WriteLine("Ange klass, till exempel 1A:");
                Console.WriteLine("Klasser:\n1A\n1B\n2A\n2B\n3A\n3B\n4A\n4B");

                string className = Console.ReadLine()?.Trim() ?? "";
                classId = ClassNameSearch.GetId(context, className);

                if (classId == null)
                {
                    Console.WriteLine("Klassen finns inte. Försök igen.\n");
                }
            }

            var addStudent = new Student
            {
                FirstName = firstName,
                LastName = lastName,
                PersonNum = personNum,
                ClassId = classId.Value
            };

            context.Students.Add(addStudent);
            context.SaveChanges();

            Console.WriteLine("Eleven har sparats.");
        }



        public static void SearchStudentOrderByClass() // GET STUDENTS FROM SPECIFIC CLASS
        {
            using var context = new Lab2Version2DBContext();
            var classNames = context.Classes.ToList(); // visa klasser
            foreach (var Class in classNames)
            {
                Console.WriteLine(Class.ClassName);
            }

            Console.WriteLine("Ange klass");

            var userSortChoice = Console.ReadLine();

            var students = context.Students
                .Where(s => s.Class.ClassName == userSortChoice)
                .ToList();
            foreach (var student in students)
            {
                Console.WriteLine($"Elev:\nFörnamn: {student.FirstName}.\nEfternamn: {student.LastName}.\n\n");
            }
        }
        public static void StudentOrderBy() //student order by
        {

            using var context = new Lab2Version2DBContext();

            Console.WriteLine(
                "1: Sortera efter förnamn( Stigande ordning):\n" +
                "2. Sortera efter efternamn( Stigande ordning):\n" +
                "3: Sortera efter förnamn(Fallande ordning):\n" +
                "4. Sortera efter efternamn (Fallande ordning):\n");

            var studentsByFirstName = context.Students            // GET ALL STUDENTS ORDERBY FIRSTNAME
                .OrderBy(s => s.FirstName)
                .ToList();

            var studentsByLastName = context.Students             // GET ALL STUDENTS ORDERBY LASTNAME
                .OrderBy(s => s.LastName)
                .ToList();

            var studentsByFirstNameDescending = context.Students            // GET ALL STUDENTS ORDERBY FIRSTNAME Descending
                .OrderByDescending(s => s.FirstName)
                .ToList();

            var studentsByLastNameDescending = context.Students             // GET ALL STUDENTS ORDERBY LASTNAME Descending
                .OrderByDescending(s => s.LastName)
                .ToList();

            int.TryParse(Console.ReadLine(), out int userChoice);

            switch (userChoice)
            {
                case 1:
                    foreach (var student in studentsByFirstName)
                    {
                        Console.WriteLine($"Elev:\nFörnamn: {student.FirstName}.\nEfternamn: {student.LastName}.\n\n");
                    }
                    break;
                case 2:
                    foreach (var student in studentsByLastName)
                    {
                        Console.WriteLine($"Elev:\nEfternamn: {student.LastName}\nFörnamn: {student.FirstName}..\n\n");
                    }
                    break;
                case 3:
                    foreach (var student in studentsByFirstNameDescending)
                    {
                        Console.WriteLine($"Elev:\nFörnamn: {student.FirstName}.\nEfternamn: {student.LastName}.\n\n");
                    }
                    break;
                case 4:
                    foreach (var student in studentsByLastNameDescending)
                    {
                        Console.WriteLine($"Elev:\nEfternamn: {student.LastName}\nFörnamn: {student.FirstName}..\n\n");
                    }
                    break;

            }
           
            }
        }


    }


