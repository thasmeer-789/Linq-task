using System;
using System.Collections.Generic;
using System.Linq;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
}

class Program
{
    static void Main()
    {
        List<Person> people = new List<Person>
        {
            new Person { Name = "Arun", Age = 28, City = "Kochi" },
            new Person { Name = "Rahul", Age = 22, City = "Kochi" },
            new Person { Name = "Meera", Age = 30, City = "Trivandrum" },
            new Person { Name = "Anjali", Age = 27, City = "Kochi" },
            new Person { Name = "Vikram", Age = 24, City = "Kochi" }
        };

        var result = people
            .Where(p => p.Age > 25 && p.City == "Kochi")
            .Select(p => new { p.Name, p.Age });

        foreach (var p in result)
        {
            Console.WriteLine($"{p.Name} - {p.Age}");
        }
    }
}