using System;

// FizzBuzz();
// FlatterLand();
// TimeLoop();

void FizzBuzz()
{
    int t = int.Parse(Console.ReadLine()!);

    for (int i = 1; i <= t; i++)
    {
        if (i % 5 == 0 && i % 3 == 0)
            Console.WriteLine("FizzBuzz");
        else if (i % 5 == 0)
            Console.WriteLine("Fizz");
        else if (i % 3 == 0)
            Console.WriteLine("Buzz");
        else
            Console.WriteLine(i);
    }
}

void FlatterLand()
{
    int firstNum = int.Parse(Console.ReadLine()!);
    int secondNum = int.Parse(Console.ReadLine()!);

    Console.WriteLine((firstNum - 1) * secondNum);
}


void TimeLoop()
{
    int n = int.Parse(Console.ReadLine()!);

    for (int i = 1; i <= n; i++)
    {
        Console.WriteLine($"{i} Abracadabra");
    }
}
