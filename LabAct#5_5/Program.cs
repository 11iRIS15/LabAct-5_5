using System;
using System.Collections.Generic;
using System.Linq;

class Employee
{
    public string Name { get; private set; }
    public double HourlyRate { get; private set; }
    public double[] DailyHours { get; private set; } // 7 days of hours

    public Employee(string name, double hourlyRate, double[] dailyHours)
    {
        Name = name;
        HourlyRate = hourlyRate;
        DailyHours = dailyHours;
    }

    public double GrossPay()
    {
        double totalHours = DailyHours.Sum();
        double regularHours = 0;
        double overtimeHours = 0;
        double dailyOvertimeHours = 0;

        // Calculate total weekly hours
        if (totalHours > 40)
        {
            regularHours = 40;
            overtimeHours = totalHours - 40;
        }
        else
        {
            regularHours = totalHours;
        }

        // Calculate daily overtime (>8 hours per day)
        foreach (var hours in DailyHours)
        {
            if (hours > 8)
            {
                dailyOvertimeHours += hours - 8;
            }
        }

        double regularPay = regularHours * HourlyRate;
        double weeklyOvertimePay = overtimeHours * HourlyRate * 1.5; // Time and a half for weekly overtime
        double dailyOvertimePay = dailyOvertimeHours * HourlyRate * 0.5; // Half-time premium for daily overtime

        return regularPay + weeklyOvertimePay + dailyOvertimePay;
    }

    public double NetPay()
    {
        double grossPay = GrossPay();
        double tax = CalculateProgressiveTax(grossPay);
        return grossPay - tax;
    }

    private double CalculateProgressiveTax(double grossPay)
    {
        if (grossPay <= 500)
            return grossPay * 0.10;
        else if (grossPay <= 1000)
            return 50 + (grossPay - 500) * 0.15;
        else if (grossPay <= 1500)
            return 125 + (grossPay - 1000) * 0.20;
        else
            return 225 + (grossPay - 1500) * 0.25;
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Employee> employees = new List<Employee>();
        Console.Write("Enter the number of employees: ");
        int employeeCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < employeeCount; i++)
        {
            Console.Write($"Enter name for employee {i + 1}: ");
            string name = Console.ReadLine();

            double hourlyRate = GetPositiveDouble($"Enter hourly rate for {name}: ");

            double[] dailyHours = new double[7];
            for (int day = 0; day < 7; day++)
            {
                dailyHours[day] = GetPositiveDouble($"Enter hours for day {day + 1} for {name}: ");
            }

            employees.Add(new Employee(name, hourlyRate, dailyHours));
        }

        DisplayPaySlips(employees);
    }

    static double GetPositiveDouble(string prompt)
    {
        double value;
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out value) && value >= 0)
            {
                return value;
            }
            Console.WriteLine("Invalid input. Please enter a non-negative number.");
        }
    }

    static void DisplayPaySlips(List<Employee> employees)
    {
        var sortedEmployees = employees.OrderByDescending(e => e.NetPay()).ToList();

        Console.WriteLine("\nPay Slips (Sorted by Net Pay):");
       

        foreach (var employee in sortedEmployees)
        {
            double grossPay = employee.GrossPay();
            double netPay = employee.NetPay();
            double tax = grossPay - netPay;

            Console.WriteLine($"Employee: {employee.Name}");
            Console.WriteLine($"Hourly Rate: ${employee.HourlyRate:F2}");
            Console.WriteLine($"Total Hours: {employee.DailyHours.Sum():F1}");
            Console.WriteLine($"Gross Pay: ${grossPay:F2}");
            Console.WriteLine($"Tax Deducted: ${tax:F2}");
            Console.WriteLine($"Net Pay: ${netPay:F2}");
           
        }
    }
}
