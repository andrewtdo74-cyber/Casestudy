using System;

class Instructor : Person, IFinance
{
    public string Department { get; set; }
    public double BaseSalary { get; set; }
    public int TeachingHours { get; set; }

    public Instructor(string id, string name, int age, string email,
        string department, double baseSalary, int teachingHours)
        : base(id, name, age, email)
    {
        Department    = department;
        BaseSalary    = baseSalary;
        TeachingHours = teachingHours;
    }

    public override void Input()
    {
        base.Input();

        Console.Write("Department: ");
        Department = Console.ReadLine();

        Console.Write("Base Salary: ");
        BaseSalary = double.Parse(Console.ReadLine());

        Console.Write("Teaching Hours: ");
        TeachingHours = int.Parse(Console.ReadLine());
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("  [INSTRUCTOR]");
        Console.WriteLine($"  ID             : {Id}");
        Console.WriteLine($"  Name           : {Name}");
        Console.WriteLine($"  Age            : {Age}");
        Console.WriteLine($"  Email          : {Email}");
        Console.WriteLine($"  Department     : {Department}");
        Console.WriteLine($"  Base Salary    : {BaseSalary:N0} VND");
        Console.WriteLine($"  Teaching Hours : {TeachingHours}");
        Console.WriteLine($"  Total Salary   : {CalculateMoney():N0} VND");
    }

    public double CalculateMoney()
    {
        return BaseSalary + TeachingHours * 200000;
    }
}