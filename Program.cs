using System;
using System.Collections.Generic;
using System.IO;

delegate void MessageDelegate(string message);

class Messages
{
    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }

    public void ShowUpper(string message)
    {
        Console.WriteLine(message.ToUpper());
    }

    public void ShowLower(string message)
    {
        Console.WriteLine(message.ToLower());
    }
}

delegate int Operation(int a, int b);

class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public int Subtract(int a, int b)
    {
        return a - b;
    }

    public int Multiply(int a, int b)
    {
        return a * b;
    }
}

class NumberChecker
{
    public bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    public bool IsOdd(int number)
    {
        return number % 2 != 0;
    }

    public bool IsPrime(int number)
    {
        if (number < 2)
            return false;

        for (int i = 2; i < number; i++)
        {
            if (number % i == 0)
                return false;
        }

        return true;
    }

    public bool IsFibonacci(int number)
    {
        if (number < 0)
            return false;

        int a = 0;
        int b = 1;

        while (a < number)
        {
            int temp = a + b;
            a = b;
            b = temp;
        }

        return a == number;
    }
}

delegate bool NumberFilter(int number);

class Filter
{
    public bool Even(int number)
    {
        return number % 2 == 0;
    }

    public bool Odd(int number)
    {
        return number % 2 != 0;
    }

    public bool Prime(int number)
    {
        if (number < 2)
            return false;

        for (int i = 2; i < number; i++)
        {
            if (number % i == 0)
                return false;
        }

        return true;
    }

    public void ShowFiltered(List<int> numbers, NumberFilter filter)
    {
        foreach (int number in numbers)
        {
            if (filter(number))
                Console.Write(number + " ");
        }

        Console.WriteLine();
    }
}

class DataCollection
{
    public event Action<string> DataChanged;

    private List<string> data = new List<string>();

    public void Add(string value)
    {
        data.Add(value);
        DataChanged?.Invoke("added: " + value);
    }

    public void Remove(string value)
    {
        if (data.Remove(value))
            DataChanged?.Invoke("removed: " + value);
    }

    public void Change(int index, string value)
    {
        if (index >= 0 && index < data.Count)
        {
            data[index] = value;
            DataChanged?.Invoke("changed: " + value);
        }
    }
}

class Program
{
    static void Main()
    {
        Messages messages = new Messages();

        MessageDelegate message = messages.ShowMessage;
        message("hello world");

        message = messages.ShowUpper;
        message("hello world");

        message = messages.ShowLower;
        message("HELLO WORLD");

        Calculator calculator = new Calculator();

        Operation operation = calculator.Add;
        Console.WriteLine("add: " + operation(10, 5));

        operation = calculator.Subtract;
        Console.WriteLine("subtract: " + operation(10, 5));

        operation = calculator.Multiply;
        Console.WriteLine("multiply: " + operation(10, 5));

        NumberChecker checker = new NumberChecker();

        Predicate<int> check = checker.IsEven;
        Console.WriteLine("even: " + check(8));

        check = checker.IsOdd;
        Console.WriteLine("odd: " + check(7));

        check = checker.IsPrime;
        Console.WriteLine("prime: " + check(7));

        check = checker.IsFibonacci;
        Console.WriteLine("fibonacci: " + check(8));

        operation = calculator.Add;
        Console.WriteLine("invoke add: " + operation.Invoke(20, 10));

        operation = calculator.Subtract;
        Console.WriteLine("invoke subtract: " + operation.Invoke(20, 10));

        operation = calculator.Multiply;
        Console.WriteLine("invoke multiply: " + operation.Invoke(20, 10));

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        Filter filter = new Filter();

        Console.Write("even numbers: ");
        filter.ShowFiltered(numbers, filter.Even);

        Console.Write("odd numbers: ");
        filter.ShowFiltered(numbers, filter.Odd);

        Console.Write("prime numbers: ");
        filter.ShowFiltered(numbers, filter.Prime);

        DataCollection collection = new DataCollection();

        collection.DataChanged += Log;

        collection.Add("apple");
        collection.Add("banana");
        collection.Change(0, "orange");
        collection.Remove("banana");
    }

    static void Log(string message)
    {
        File.AppendAllText("log.txt", message + Environment.NewLine);
        Console.WriteLine("log: " + message);
    }
}