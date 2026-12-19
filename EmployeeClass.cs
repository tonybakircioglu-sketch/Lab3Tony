using Lab3Tony.Data;
using Lab3Tony.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3Tony
{
    internal class EmployeeClass
    {

        public static void searchForStaff() // List all employees
        {
            using var context = new Lab2Version2DBContext();
            var staff = context.Employees
                .ToList();
            foreach (var employee in staff)
            {
                Console.WriteLine($"Personal:\n Roll: {employee.Roles}.\nFörnamn: {employee.FirstName}.\nEfternamn: {employee.LastName}.\n\n");

            }

        }




        public static void searchForTeacher() // Search for Teacher 
        {
            using var context = new Lab2Version2DBContext();
            var teacherSearch = context.Employees
                 .Where(t => t.Roles.Any(r => r.JobTitle == "lärare"))
                 .ToList();

            foreach (var teacher in teacherSearch)
            {
                Console.WriteLine($"Lärare:\nFörnamn: {teacher.FirstName}.\nEfternamn: {teacher.LastName}.\n\n");

            }
        }




        public static void searchForAdmin() // Search for admin
        {
            using var context = new Lab2Version2DBContext();
            var AdminSearch = context.Employees
                 .Where(t => t.Roles.Any(r => r.JobTitle == "Admin"))
                 .ToList();

            foreach (var teacher in AdminSearch)
            {
                Console.WriteLine($"Admin:\nFörnamn: {teacher.FirstName}.\nEfternamn: {teacher.LastName}.\n\n");

            }
        }




        public static void AddStaff() // Add Staff 
        {
            using var context = new Lab2Version2DBContext();

            Console.WriteLine("Lägg personal:");
            Console.Clear();

            Console.WriteLine("Ange förnamn:");
            var firstName = Console.ReadLine();
            Console.Clear();

            Console.WriteLine("Ange efternamn:");
            var lastName = Console.ReadLine();
            Console.Clear();

            Console.WriteLine("Ange roll:\n" +
                "1.Lärare:\n" +
                "2.Admin:\n" +
                "3.Rektor\n" +
                "4.Annat\n");
            if (!int.TryParse(Console.ReadLine(), out int roleChoice))
            {
                return;
            }

            string? jobTitle = roleChoice switch
            {
                1 => "lärare",
                2 => "Admin",
                3 => "Rektor",
                4 => "Annat",
                _ => null
            };

            if (jobTitle is null)
            {
                return;
            }

            var role = context.Roles.FirstOrDefault(r => r.JobTitle == jobTitle)
                ?? new Role { JobTitle = jobTitle };

            var addStaff = new Employee
            {
                FirstName = firstName,
                LastName = lastName,
                Roles = new List<Role> { role }
            };

            context.Employees.Add(addStaff);
            context.SaveChanges();
        }

        public static void searchstaffMenu()
        {
            Console.WriteLine(
                "Menyval:\n" +
                "1. Hämta alla Anställda:\n" +
                "2. Hämta Lärare:\n" +
                "3. Hämta Admin:\n");

            int.TryParse(Console.ReadLine(), out int choice);
            switch (choice)
            {
                case 1:
                    EmployeeClass.searchForStaff();
                    break;

                case 2:
                    EmployeeClass.searchForTeacher();
                    break;

                case 3:
                    EmployeeClass.searchForAdmin();
                    break;
            }

        }
    }
}
