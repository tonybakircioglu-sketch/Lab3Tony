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
                    Console.WriteLine("Skriv ett nummer från 0 till 5.");
                    continue;
                }

                switch (choice)
                {
                    case 0:
                        Console.WriteLine("Programmet avslutas.");
                        return;

                    case 1:
                        StudentClass.StudentOrderBy();
                        break;

                    case 2:
                        StudentClass.SearchStudentOrderByClass();
                        break;

                    case 3:
                        StudentClass.AddStudents();
                        break;

                    case 4:
                        EmployeeClass.SearchStaffMenu();
                        break;

                    case 5:
                        EmployeeClass.AddStaff();
                        break;

                    case 6:
                        CourseClass.ShowActiveCourses();
                        break;
                    case 7:
                        DepartmentClass.CountStaffPerDepartment();
                        break;
                    case 8:
                        StudentClass.StudentOverview();
                            break;
                    case 9:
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








