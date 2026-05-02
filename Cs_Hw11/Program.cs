using System;
using Cs_Hw11;
Example1();
Example2();
Example3();
Example4();
Example5();
Example6();
Example7();

void Example1()
{
    Console.WriteLine("Task-1");

    int n = 34;

    Console.WriteLine(n.IsFibonacci());
}

void Example2()
{
    Console.WriteLine("Task-2");

    string text = "Hello world from C#";

    Console.WriteLine(text.WordCount());
}

void Example3()
{
    Console.WriteLine("Task-3");

    string text = "Hello world from C#";

    Console.WriteLine(text.LastWordLength());
}

void Example4()
{
    Console.WriteLine("Task-4");

    string s1 = "{}[]";
    string s2 = "[}]";

    Console.WriteLine(s1.IsValidBrackets());
    Console.WriteLine(s2.IsValidBrackets());
}

void Example5()
{
    Console.WriteLine("Task-5");

    int[] arr = { 1, 2, 3, 4, 5, 6 };

    int[] even = arr.Filter(x => x % 2 == 0);

    foreach (var x in even)
        Console.WriteLine(x);
}

void Example6()
{
    Console.WriteLine("Task-6");

    DayTemperature[] days =
    {
        new DayTemperature(10, 20),
        new DayTemperature(5, 25),
        new DayTemperature(15, 18)
    };

    var best = days.BestTemperatureDay();
    Console.WriteLine($"Max: {best.Max}, Min: {best.Min}");
}

void Example7()
{
    Console.WriteLine("Task-7");

    StudentGrades[] students =
    {
        new StudentGrades("Ivan", new int[] { 5, 4, 5 }),
        new StudentGrades("Petro", new int[] { 3, 4, 3 })
    };

    var best = students.BestStudent();
    Console.WriteLine(best.Name);
}