
using System;
#region Q1
struct Person
{
    public string Name;
    public int Age;
}

class Program
{
    static void Main()
    {
        Person[] people = new Person[3]
        {
            new Person { Name = "Alice", Age = 30 },
            new Person { Name = "Bob", Age = 25 },
            new Person { Name = "Charlie", Age = 35 }
        };

        foreach (var person in people)
        {
            Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
        }
    }
}
#endregion