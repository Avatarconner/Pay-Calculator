using System;
using System.Collections.Generic;

namespace Pay_Calculations
{
    internal class Program
    {
        // Define a class to hold employee data
        class Employee
        {
            public string Name { get; set; }
            public string WorkType { get; set; }
            public double TotalPay { get; set; }
        }

        static void Main(string[] args)
        {
            int numberOfEmployees;
            string employeeName;
            double hoursWorked;
            double hourlyRate;
            double totalPay;
            double weeklyPay;
            double annualSalary;
            string workType;

            // List to store employee data
            var employees = new List<Employee>();

            Console.WriteLine("\nEnter the number of employees: ");
            numberOfEmployees = Convert.ToInt32(Console.ReadLine());

            // Validate the number of employees
            if (numberOfEmployees <= 0)
            {
                Console.WriteLine("Invalid number of employees. Please enter a positive integer.");
                return;
            }
            // Loop through the number of employees
            Console.WriteLine("\nEnter the employee details:");
            // Loop to gather employee data


            for (int profile = 0; profile < numberOfEmployees; profile++)
            {
                Console.WriteLine($"\nEmployee {profile +1 }'s name: ");
                employeeName = Console.ReadLine();

                Console.WriteLine("\nFull time or Part time? (Enter 'full' for salaried or 'part' for hourly): ");
                workType = Console.ReadLine().ToLower();

                if (workType == "part")
                {
                    Console.WriteLine("\nEnter the number of hours worked: ");
                    hoursWorked = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("\nEnter the hourly rate: ");
                    hourlyRate = Convert.ToDouble(Console.ReadLine());
                    weeklyPay = hoursWorked * hourlyRate;
                }
                else if (workType == "full")
                {
                    hoursWorked = 40;
                    Console.WriteLine("\nEnter the hourly rate: ");
                    hourlyRate = Convert.ToDouble(Console.ReadLine());
                    weeklyPay = hoursWorked * hourlyRate;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter 'full' for salaried or 'part' for hourly.");
                    continue;
                }

                // Add employee data to the list
                employees.Add(new Employee
                {
                    Name = employeeName,
                    WorkType = workType,
                    TotalPay = weeklyPay
                });

                
                totalPay = weeklyPay * 2; // Calculate total pay for each paycheck period (2 weeks)

                annualSalary = totalPay * 26; // Calculate annual salary based on bi-weekly pay

            }

            // Display all employee data after the loop
            Console.WriteLine("\nEmployee Summary:");
            Console.WriteLine("\nEmployee Name:\tWork Type:\tWeekly Pay: \tBi-Weekly Pay: \tAnnual Pay: \n");
            foreach (var emp in employees)
            {

                // make list of employees with their total pay
                Console.WriteLine($"\n{emp.Name}\t\t{emp.WorkType}\t\t{emp.TotalPay:C}\t\t{emp.TotalPay * 2:C}\t\t{emp.TotalPay * 26:C}");

            }

            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}