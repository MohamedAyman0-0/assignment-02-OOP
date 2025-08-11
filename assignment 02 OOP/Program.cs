
using System;
//#region Q1
//struct Person
//{
//    public string Name;
//    public int Age;
//}

//class Program
//{
//    static void Main()
//    {
//        Person[] people = new Person[3]
//        {
//            new Person { Name = "Alice", Age = 30 },
//            new Person { Name = "Bob", Age = 25 },
//            new Person { Name = "Charlie", Age = 35 }
//        };

//        foreach (var person in people)
//        {
//            Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
//        }
//    }
//}
//#endregion
//#region Q2
//struct Point
//{
//    public double X;
//    public double Y;
//}

//class Program
//{
//    static void Main()
//    {
//        Point p1, p2;

//        Console.Write("Enter coordinates of point 1 (X Y): ");
//        var parts1 = Console.ReadLine().Split();
//        p1.X = double.Parse(parts1[0]);
//        p1.Y = double.Parse(parts1[1]);

//        Console.Write("Enter coordinates of point 2 (X Y): ");
//        var parts2 = Console.ReadLine().Split();
//        p2.X = double.Parse(parts2[0]);
//        p2.Y = double.Parse(parts2[1]);

//        double dx = p2.X - p1.X;
//        double dy = p2.Y - p1.Y;
//        double distance = Math.Sqrt(dx * dx + dy * dy);

//        Console.WriteLine($"Distance: {distance:F2}");
//    }
//}
//#endregion
//#region Q3


//struct Person
//{
//    public string Name;
//    public int Age;
//}

//class Program
//{
//    static void Main()
//    {
//        Person[] people = new Person[3];
//        for (int i = 0; i < 3; i++)
//        {
//            Console.Write($"Enter name for person {i + 1}: ");
//            people[i].Name = Console.ReadLine();
//            Console.Write($"Enter age for person {i + 1}: ");
//            people[i].Age = int.Parse(Console.ReadLine());
//        }

//        Person oldest = people[0];
//        foreach (var person in people)
//        {
//            if (person.Age > oldest.Age)
//                oldest = person;
//        }

//        Console.WriteLine($"\nOldest person: {oldest.Name}, Age: {oldest.Age}");
//    }
//}

//#endregion
#region Q4


struct Rectangle
{
    private double width;
    private double height;

    public double Width
    {
        get => width;
        set
        {
            if (value < 0)
                Console.WriteLine("Error: Width cannot be negative.");
            else
                width = value;
        }
    }

    public double Height
    {
        get => height;
        set
        {
            if (value < 0)
                Console.WriteLine("Error: Height cannot be negative.");
            else
                height = value;
        }
    }

    public double Area => width * height;

    public void DisplayInfo()
    {
        Console.WriteLine($"Width: {width}, Height: {height}, Area: {Area}");
    }
}

class Program
{
    static void Main()
    {
        Rectangle rect = new Rectangle();

        Console.Write("Enter width: ");
        rect.Width = double.Parse(Console.ReadLine());

        Console.Write("Enter height: ");
        rect.Height = double.Parse(Console.ReadLine());

        rect.DisplayInfo();
    }
}

#endregion