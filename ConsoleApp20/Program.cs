using System;
using System.Collections.Generic;
using System.Linq;

public class Employee
{
    public string FullName { get; set; }
    public string Position { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public decimal Salary { get; set; }

    public Employee(string fullName, string position, string phone, string email, decimal salary)
    {
        FullName = fullName;
        Position = position;
        Phone = phone;
        Email = email;
        Salary = salary;
    }

    public override string ToString()
    {
        return $"{FullName} | {Position} | {Phone} | {Email} | {Salary}";
    }
}
public class Company
{
    public string Name { get; set; }
    public DateTime Founded { get; set; }
    public string BusinessProfile { get; set; }
    public string Director { get; set; }
    public int EmployeesCount { get; set; }
    public string Address { get; set; }
    public List<Employee> Employees { get; set; } = new();

    public Company(string name, DateTime founded, string profile, string director, int count, string address)
    {
        Name = name;
        Founded = founded;
        BusinessProfile = profile;
        Director = director;
        EmployeesCount = count;
        Address = address;
    }

    public void Show()
    {
        Console.WriteLine($"{Name} | {BusinessProfile} | {Director} | {EmployeesCount} | {Address} | Founded: {Founded.ToShortDateString()}");
        if (Employees.Count > 0)
        {
            Console.WriteLine("Співробітники:");
            foreach (var e in Employees)
                Console.WriteLine("  " + e);
        }
    }
}


class Program
{
    static void Main()
    {
        var companies = new List<Company>()
        {
            new Company("Foodies Ltd", new DateTime(2020,5,10),"Food","John White",120,"London"),
            new Company("TechMaster", new DateTime(2018,3,15),"IT","Alice Black",250,"New York"),
            new Company("MarketingPro", new DateTime(2021,7,20),"Marketing","David Green",80,"London"),
            new Company("WhiteFood Corp", new DateTime(2019,1,1),"Food","Peter Black",200,"London"),
            new Company("Innovate IT", new DateTime(2022,2,2),"IT","Lionel White",50,"Paris")
        };

        companies[0].Employees.Add(new Employee("Lionel Messi", "Manager", "2312345", "di.messi@example.com", 5000));
        companies[0].Employees.Add(new Employee("Jane Doe", "Analyst", "4412345", "jane.doe@example.com", 3500));

        companies[1].Employees.Add(new Employee("Alice Smith", "Manager", "2311111", "alice@example.com", 6000));
        companies[1].Employees.Add(new Employee("Bob Brown", "Developer", "3312345", "bob@example.com", 4000));

        //1
        Console.WriteLine("=== Всі фірми ===");
        foreach (var c in companies) c.Show();

        Console.WriteLine("\n=== Фірми з Food у назві ===");
        foreach (var c in companies.Where(c => c.Name.Contains("Food"))) c.Show();

        Console.WriteLine("\n=== Фірми з маркетингу ===");
        foreach (var c in companies.Where(c => c.BusinessProfile == "Marketing")) c.Show();

        Console.WriteLine("\n=== Фірми маркетинг або IT ===");
        foreach (var c in companies.Where(c => c.BusinessProfile == "Marketing" || c.BusinessProfile == "IT")) c.Show();

        Console.WriteLine("\n=== Фірми з >100 співробітників ===");
        foreach (var c in companies.Where(c => c.EmployeesCount > 100)) c.Show();

        Console.WriteLine("\n=== Фірми з 100-300 співробітників ===");
        foreach (var c in companies.Where(c => c.EmployeesCount >= 100 && c.EmployeesCount <= 300)) c.Show();

        Console.WriteLine("\n=== Фірми в Лондоні ===");
        foreach (var c in companies.Where(c => c.Address == "London")) c.Show();

        Console.WriteLine("\n=== Фірми з директором White ===");
        foreach (var c in companies.Where(c => c.Director.Contains("White"))) c.Show();

        Console.WriteLine("\n=== Фірми засновані >2 років тому ===");
        foreach (var c in companies.Where(c => (DateTime.Now - c.Founded).TotalDays > 365 * 2)) c.Show();

        Console.WriteLine("\n=== Фірми з 123 дня від заснування ===");
        foreach (var c in companies.Where(c => (DateTime.Now - c.Founded).TotalDays >= 123)) c.Show();

        Console.WriteLine("\n=== Директор Black і назва містить White ===");
        foreach (var c in companies.Where(c => c.Director.Contains("Black") && c.Name.Contains("White"))) c.Show();

        //3
        Console.WriteLine("\n=== Всі співробітники Foodies Ltd ===");
        foreach (var e in companies[0].Employees) Console.WriteLine(e);

        Console.WriteLine("\n=== Співробітники >4000 ===");
        foreach (var e in companies.SelectMany(c => c.Employees).Where(e => e.Salary > 4000)) Console.WriteLine(e);

        Console.WriteLine("\n=== Співробітники посада Manager ===");
        foreach (var e in companies.SelectMany(c => c.Employees).Where(e => e.Position == "Manager")) Console.WriteLine(e);

        Console.WriteLine("\n=== Співробітники телефон починається з 23 ===");
        foreach (var e in companies.SelectMany(c => c.Employees).Wher
