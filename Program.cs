using Lab3Tony.Lab3Tony;

namespace Lab3Tony
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine(
                    "\n--------- Skolsystemet ---------\n" +
                    "1. Hämta alla studenter\n" +
                    "2. Hämta studenter från en klass\n" +
                    "3. Lägg till student\n" +
                    "4. Hämta personal\n" +
                    "5. Lägg till personal\n"+
                    "6. Se aktiva kurser\n"+
                    "7. Se anställda per avdelning\n" +
                    "8. Se studentöversikt\n"+
                    "9. Sätt betyg \n"+
                    "0. Avsluta");

                Console.Write("Välj: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Skriv ett nummer från 0 till 9.");
                    continue;
                }

                switch (choice)
                {
                    case 0:
                        Console.Clear();
                        Console.WriteLine("Programmet avslutas.");
                        return;

                    case 1:
                        Console.Clear();
                        StudentClass.StudentOrderBy();
                        break;

                    case 2:
                        Console.Clear();
                        StudentClass.SearchStudentOrderByClass();
                        break;

                    case 3:
                        Console.Clear();
                        StudentClass.AddStudents();
                        break;

                    case 4:
                        Console.Clear();
                        EmployeeClass.SearchStaffMenu();
                        break;

                    case 5:
                        Console.Clear();

                        EmployeeClass.AddStaff();
                        break;

                    case 6:
                        Console.Clear();
                        CourseClass.ShowActiveCourses();
                        break;
                    case 7:
                        Console.Clear();
                        DepartmentClass.CountStaffPerDepartment();
                        break;
                    case 8:
                        Console.Clear();
                        StudentClass.StudentOverview();
                            break;
                    case 9:
                        Console.Clear();
                        GradeClass.SetGrade();
                        break;
                    default:
                        Console.WriteLine("Ogiltigt menyval.");
                        break;
                }
            }
        }
    }
}








