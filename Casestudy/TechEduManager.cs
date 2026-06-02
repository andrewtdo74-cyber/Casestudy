using System;
using System.Collections.Generic;
using System.IO;

class TechEduManager
{
    private List<Person> persons = new List<Person>();
    private const string FILE_PATH = "techedu.txt";

    public void Run()
    {
        LoadFromFile();

        while (true)
        {
            Console.WriteLine("\n================ TECHEDU MANAGER ================");
            Console.WriteLine("1. Them moi nhan su (Hoc vien / Giang vien)");
            Console.WriteLine("2. Hien thi danh sach toan bo nhan su");
            Console.WriteLine("3. Tim kiem nhan su theo ID");
            Console.WriteLine("4. Tinh luong giang vien va hoc phi hoc vien");
            Console.WriteLine("5. Hien thi danh sach hoc vien xuat sac (Diem >= 8.0)");
            Console.WriteLine("6. Luu du lieu xuong File");
            Console.WriteLine("7. Thoat chuong trinh");
            Console.WriteLine("=================================================");
            Console.Write("Vui long chon chuc nang (1-7): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddPerson(); break;
                case "2": ShowAll(); break;
                case "3": FindById(); break;
                case "4": CalculateAll(); break;
                case "5": ShowExcellentStudents(); break;
                case "6": SaveToFile(); break;
                case "7": return;
                default: Console.WriteLine("Lua chon khong hop le!"); break;
            }
        }
    }

    private void AddPerson()
    {
        Console.WriteLine("\n1. Hoc vien (Student)");
        Console.WriteLine("2. Giang vien (Instructor)");
        Console.Write("Chon loai: ");
        string type = Console.ReadLine();

        Person p = null;

        try
        {
            if (type == "1")
                p = new Student("", "", 0, "", "", 0, 0);
            else if (type == "2")
                p = new Instructor("", "", 0, "", "", 0, 0);
            else
            {
                Console.WriteLine("Loai khong hop le!");
                return;
            }

            p.Input();
            persons.Add(p);
            Console.WriteLine("Them nhan su thanh cong!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Loi nhap lieu: {ex.Message}");
        }
    }

    private void ShowAll()
    {
        if (persons.Count == 0)
        {
            Console.WriteLine("Danh sach trong!");
            return;
        }

        Console.WriteLine("\n========= DANH SACH NHAN SU =========");
        foreach (Person p in persons)
        {
            p.DisplayInfo();
            Console.WriteLine("--------------------------------------");
        }
    }

    private void FindById()
    {
        Console.Write("Nhap ID can tim: ");
        string id = Console.ReadLine();

        foreach (Person p in persons)
        {
            if (p.Id == id)
            {
                p.DisplayInfo();
                return;
            }
        }

        Console.WriteLine("Khong tim thay nhan su!");
    }

    private void CalculateAll()
    {
        double totalSalary  = 0;
        double totalTuition = 0;

        foreach (Person p in persons)
        {
            if (p is Instructor i)
            {
                totalSalary += i.CalculateMoney();
                Console.WriteLine($"  {i.Name} : {i.CalculateMoney():N0} VND");
            }
            else if (p is Student s)
            {
                totalTuition += s.CalculateMoney();
                Console.WriteLine($"  {s.Name} : {s.CalculateMoney():N0} VND");
            }
        }

        Console.WriteLine($"\nTong luong giang vien : {totalSalary:N0} VND");
        Console.WriteLine($"Tong hoc phi hoc vien : {totalTuition:N0} VND");
    }

    private void ShowExcellentStudents()
    {
        bool found = false;

        Console.WriteLine("\n========= HOC VIEN XUAT SAC =========");
        foreach (Person p in persons)
        {
            if (p is Student s && s.Score >= 8.0)
            {
                s.DisplayInfo();
                Console.WriteLine("--------------------------------------");
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("Khong co hoc vien xuat sac!");
    }

    private void SaveToFile()
    {
        using (StreamWriter sw = new StreamWriter(FILE_PATH))
        {
            foreach (Person p in persons)
            {
                if (p is Student s)
                    sw.WriteLine($"Student|{s.Id}|{s.Name}|{s.Age}|{s.Email}|{s.CourseName}|{s.Score}|{s.TuitionFee}");
                else if (p is Instructor i)
                    sw.WriteLine($"Instructor|{i.Id}|{i.Name}|{i.Age}|{i.Email}|{i.Department}|{i.BaseSalary}|{i.TeachingHours}");
            }
        }
        Console.WriteLine("Luu du lieu thanh cong!");
    }

    private void LoadFromFile()
    {
        if (!File.Exists(FILE_PATH))
            return;

        persons.Clear();

        using (StreamReader sr = new StreamReader(FILE_PATH))
        {
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                string[] parts = line.Split('|');
                try
                {
                    if (parts[0] == "Student")
                        persons.Add(new Student(
                            parts[1], parts[2],
                            int.Parse(parts[3]),
                            parts[4], parts[5],
                            double.Parse(parts[6]),
                            double.Parse(parts[7])
                        ));
                    else if (parts[0] == "Instructor")
                        persons.Add(new Instructor(
                            parts[1], parts[2],
                            int.Parse(parts[3]),
                            parts[4], parts[5],
                            double.Parse(parts[6]),
                            int.Parse(parts[7])
                        ));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Loi doc file: {ex.Message}");
                }
            }
        }
        Console.WriteLine("Doc du lieu thanh cong!");
    }
}