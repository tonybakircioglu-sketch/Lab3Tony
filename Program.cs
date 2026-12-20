namespace Lab3Tony
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("---------Skolsystemet--------\n" +
                "Menyval:\n" +
                "1. Hämta alla studenter:\n" +
                "2. Hämta alla studenter från en klass:\n" +
                "3. Lägg till nya studenter:\n" +
                "4. Hämta personal:\n" +
                "5. Lägg till ny personal:");

            int.TryParse(Console.ReadLine(), out int choice);

            switch (choice)
            {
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
                    EmployeeClass.searchstaffMenu();
                    break;
                case 5:
                    EmployeeClass.AddStaff();
                    break;

                default:
                    Console.WriteLine("Ogiltigt menyval.");
                    break;
            }
        }

    }

}



