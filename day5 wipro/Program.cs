#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

interface ITest
{
    void DefaultMethod() => Console.WriteLine("Default Interface Method (C# 8)");
}

struct TestStruct
{
    public readonly int GetValue() => 10; // Readonly member
}

class Person
{
    public int Age { get; set; }
}

class Program : ITest
{
    // Tuple + Named Tuple
    static (string name, int age) GetPerson() => ("John", 25);

    // Ref Return
    static ref int GetRef(int[] arr, int index) => ref arr[index];

    // Async Stream
    static async IAsyncEnumerable<int> GetNumbers()
    {
        for (int i = 1; i <= 3; i++)
        {
            await Task.Delay(200);
            yield return i;
        }
    }

    static async Task Main()
    {
        Console.WriteLine("---- C# 7 Features ----");

        // 1. Tuples + Deconstruction
        var (name, age) = GetPerson();
        Console.WriteLine($"Tuple: {name}, {age}");

        // 2. Pattern Matching
        object obj = 10;
        if (obj is int x)
            Console.WriteLine($"Pattern Matching: {x}");

        // 3. Local Function
        int Add(int a, int b) => a + b;
        Console.WriteLine($"Local Function: {Add(2, 3)}");

        // 4. Ref Return
        int[] nums = { 1, 2, 3 };
        ref int val = ref GetRef(nums, 0);
        val = 100;
        Console.WriteLine($"Ref Return: {nums[0]}");

        // 5. Out Variable
        if (int.TryParse("123", out int num))
            Console.WriteLine($"Out Variable: {num}");

        // 6. Expression-bodied
        int Square(int n) => n * n;
        Console.WriteLine($"Expression-bodied: {Square(4)}");

        // 7. Throw Expression
        string GetName(string n) => n ?? throw new ArgumentNullException();
        Console.WriteLine($"Throw Expression: {GetName("C#")}");

        // 8. Numeric Literals
        int binary = 0b1010;
        int big = 1_000_000;
        Console.WriteLine($"Numeric Literals: {binary}, {big}");

        Console.WriteLine("\n---- C# 8 Features ----");

        // 9. Nullable Reference Types
        string? nullableName = null;
        Console.WriteLine($"Nullable: {nullableName?.Length}");

        // 10. Switch Expression
        int value = 2;
        string result = value switch
        {
            1 => "One",
            2 => "Two",
            _ => "Other"
        };
        Console.WriteLine($"Switch Expression: {result}");

        // 11. Async Streams
        Console.Write("Async Stream: ");
        await foreach (var i in GetNumbers())
            Console.Write(i + " ");
        Console.WriteLine();

        // 12. Using Declaration
        using var reader = new StringReader("Hello");
        Console.WriteLine($"Using Declaration: {reader.ReadToEnd()}");

        // 13. Indices and Ranges
        int[] arr = { 1, 2, 3, 4, 5 };
        var slice = arr[1..4];
        Console.WriteLine($"Range: {string.Join(",", slice)}");

        // 14. Property Pattern
        var p = new Person { Age = 20 };
        if (p is { Age: > 18 })
            Console.WriteLine("Property Pattern: Adult");

        // 15. Static Local Function
        static int Cube(int x) => x * x * x;
        Console.WriteLine($"Static Local Function: {Cube(3)}");

        // 16. Readonly Member
        TestStruct ts = new TestStruct();
        Console.WriteLine($"Readonly Member: {ts.GetValue()}");

        // 17. Null-Coalescing Assignment
        string test = null;
        test ??= "Default Value";
        Console.WriteLine($"Null-Coalescing Assignment: {test}");

        // 18. Default Interface Method
        ITest objTest = new Program();
        objTest.DefaultMethod();
    }
}
