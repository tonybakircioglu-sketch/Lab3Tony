using Lab3Tony.Data;
using Lab3Tony.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3Tony
{
      public static class EmployeeClass
        {
            public static void SearchStaffMenu()
            {
                using var context = new Lab2Version2DBContext();

                while (true)
                {
                    Console.WriteLine(
                        "\nPersonalmeny:\n" +
                        "1. Visa alla anställda\n" +
                        "2. Visa lärare\n" +
                        "3. Visa admin\n" +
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
                            SearchForStaff();
                            break;

                        case 2:
                            SearchForTeacher();
                            break;

                        case 3:
                            SearchForAdmin();
                            break;

                        default:
                            Console.WriteLine("Ogiltigt menyval.");
                            break;
                    }
                }
            }

            public static void SearchForStaff()
            {
                using var context = new Lab2Version2DBContext();

                var staff = context.Employees
                    .Include(employee => employee.Roles)
                    .OrderBy(employee => employee.LastName)
                    .ThenBy(employee => employee.FirstName)
                    .ToList();

                if (staff.Count == 0)
                {
                    Console.WriteLine("Det finns ingen personal.");
                    return;
                }

                foreach (var employee in staff)
                {
                    string roleNames = string.Join(
                        ", ",
                        employee.Roles.Select(role => role.JobTitle));

                    Console.WriteLine(
                        $"Roll: {roleNames}\n" +
                        $"Namn: {employee.FirstName} {employee.LastName}\n");
                }
            }

            public static void SearchForTeacher()
            {
                using var context = new Lab2Version2DBContext();

                var teachers = context.Employees
                    .Where(employee =>
                        employee.Roles.Any(role => role.JobTitle == "Lärare"))
                    .OrderBy(employee => employee.LastName)
                    .ThenBy(employee => employee.FirstName)
                    .ToList();

                PrintEmployees(teachers);
            }

            public static void SearchForAdmin()
            {
                using var context = new Lab2Version2DBContext();

                var admins = context.Employees
                    .Where(employee =>
                        employee.Roles.Any(role => role.JobTitle == "Admin"))
                    .OrderBy(employee => employee.LastName)
                    .ThenBy(employee => employee.FirstName)
                    .ToList();

                PrintEmployees(admins);
            }

            public static void AddStaff()
            {
                using var context = new Lab2Version2DBContext();

                string? firstName = ReadRequiredText("förnamn");
                if (firstName == null)
                    return;

                string? lastName = ReadRequiredText("efternamn");
                if (lastName == null)
                    return;

                var roles = context.Roles
                    .OrderBy(role => role.Id)
                    .ToList();

                if (roles.Count == 0)
                {
                    Console.WriteLine("Det finns inga roller i databasen.");
                    return;
                }

                Console.WriteLine("\nVälj roll, eller skriv 0 för att avbryta:");

                for (int i = 0; i < roles.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {roles[i].JobTitle}");
                }

                if (!int.TryParse(Console.ReadLine(), out int roleChoice))
                {
                    Console.WriteLine("Ogiltigt rollval.");
                    return;
                }

                if (roleChoice == 0)
                    return;

                if (roleChoice < 1 || roleChoice > roles.Count)
                {
                    Console.WriteLine("Det rollnumret finns inte.");
                    return;
                }

                var selectedRole = roles[roleChoice - 1];

                var newEmployee = new Employee
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Roles = new List<Role> { selectedRole }
                };

                context.Employees.Add(newEmployee);
                context.SaveChanges();

                Console.WriteLine("Personalen har sparats.");
            }

            private static string? ReadRequiredText(string label)
            {
                while (true)
                {
                    Console.WriteLine(
                        $"Ange {label}, eller skriv AVBRYT för att gå tillbaka:");

                    string? input = Console.ReadLine()?.Trim();

                    if (string.Equals(
                        input,
                        "AVBRYT",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return null;
                    }

                    if (!string.IsNullOrWhiteSpace(input))
                        return input;

                    Console.WriteLine($"{label} får inte vara tomt.");
                }
            }

            private static void PrintEmployees(
                System.Collections.Generic.IEnumerable<Employee> employees)
            {
                var employeeList = employees.ToList();

                if (employeeList.Count == 0)
                {
                    Console.WriteLine("Ingen personal hittades.");
                    return;
                }

                foreach (var employee in employeeList)
                {
                    Console.WriteLine(
                        $"{employee.FirstName} {employee.LastName}");
                }
            }
        }
    }
