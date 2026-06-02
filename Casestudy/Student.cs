using System;

class Student : Person, IFinance
{
    public string CourseName { get; set; }
    public double Score { get; set; }
    public double TuitionFee { get; set; }

    public Student(string id, string name, int age, string email,
        string courseName, double score, double tuitionFee)
        : base(id, name, age, email)
    {
        CourseName  = courseName;
        Score       = score;
        TuitionFee  = tuitionFee;
    }

    public override void Input()
    {
        base.Input();

        Console.Write("Course Name: ");
        CourseName = Console.ReadLine();

        Console.Write("Score (0-10): ");
        Score = double.Parse(Console.ReadLine());

        Console.Write("Tuition Fee: ");
        TuitionFee = double.Parse(Console.ReadLine());
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("  [STUDENT]");
        Console.WriteLine($"  ID          : {Id}");
        Console.WriteLine($"  Name        : {Name}");
        Console.WriteLine($"  Age         : {Age}");
        Console.WriteLine($"  Email       : {Email}");
        Console.WriteLine($"  Course      : {CourseName}");
        Console.WriteLine($"  Score       : {Score}");
        Console.WriteLine($"  Tuition Fee : {CalculateMoney():N0} VND");
    }

    public double CalculateMoney()
    {
        if (Score >= 8.0)
            return TuitionFee * 0.9;
        return TuitionFee;
    }
}