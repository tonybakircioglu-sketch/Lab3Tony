using Lab3Tony.Data;
using Lab3Tony.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab3Tony
{
    internal class DepartmentClass
    {
        public static void CountStaffPerDepartment()
        {
            while (true)
            {
                Console.WriteLine(
                    "\nPersonalmeny:\n" +
                    "1. Visa antal Lärare per avdelning\n" +
                    "2. Visa antal Administratörer per avdelning\n" +
                    "3. Visa antal Rektorer per avdelning\n"+
                    "0. Tillbaka");

                Console.Write("Välj: ");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Skriv ett nummer från 0 till 3.");
                    continue;
                }

                switch (choice)
                {
                    case 0:
                        return;

                    case 1:
                        CountTeacherPerDepartment();
                        break;

                    case 2:
                        CountAdminPerDepartment();
                        break;

                    case 3:
                        CountPrincipalPerDepartment();
                        break;

                    default:
                        Console.WriteLine("Ogiltigt menyval.");
                        break;
                }
            }
        }

        public static void CountTeacherPerDepartment()
        {
            using var context = new Lab2Version2DBContext();

            var teacherCounts = context.Departments
            .Select(department => new
            {
                department.DepartmentName,
                TeacherCount = department.Employees
            .Count(employee => employee.Roles
            .Any(role => role.JobTitle == "Lärare"))
            })
            .OrderBy(result => result.DepartmentName)
            .ToList();

            foreach (var department in teacherCounts)
            {
                Console.WriteLine($"Avdelning: {department.DepartmentName}\n" +
                    $"Antal lärare:\n{department.TeacherCount}");
            }
        }
        public static void CountAdminPerDepartment()
        {
            using var context = new Lab2Version2DBContext();

            var adminCounts = context.Departments
            .Select(department => new
            {
                department.DepartmentName,
                AdminCount = department.Employees
            .Count(employee => employee.Roles
            .Any(role => role.JobTitle == "Admin"))
            })
            .OrderBy(result => result.DepartmentName)
            .ToList();

            foreach (var department in adminCounts)
            {
                Console.WriteLine($"Avdelning: {department.DepartmentName}\n" +
                    $"Antal Admins:\n{department.AdminCount}");
            }
        }
             public static void CountPrincipalPerDepartment()
        {
            using var context = new Lab2Version2DBContext();

            var principalCounts = context.Departments
            .Select(department => new
            {
                department.DepartmentName,
                PrincipalCount = department.Employees
            .Count(employee => employee.Roles
            .Any(role => role.JobTitle == "Rektor"))
            })
            .OrderBy(result => result.DepartmentName)
            .ToList();

            foreach (var department in principalCounts)
            {
                Console.WriteLine($"Avdelning: {department.DepartmentName}\n" +
                    $"Antal Rektorer:\n{department.PrincipalCount}");
            }
        }
    }
}
