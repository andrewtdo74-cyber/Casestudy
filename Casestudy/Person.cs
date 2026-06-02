using System;

abstract class Person
{
    public string Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }

    public Person(string id, string name, int age, string email)
    {
        Id    = id;
        Name  = name;
        Age   = age;
        Email = email;
    }

    public virtual void Input()
    {
        Console.Write("ID: ");
        Id = Console.ReadLine();

        Console.Write("Name: ");
        Name = Console.ReadLine();

        Console.Write("Age: ");
        Age = int.Parse(Console.ReadLine());

        Console.Write("Email: ");
        Email = Console.ReadLine();
    }

    public abstract void DisplayInfo();
}