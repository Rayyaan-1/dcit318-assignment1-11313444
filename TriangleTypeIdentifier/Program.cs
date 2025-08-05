using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter side A: ");
        double sideA = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter side B: ");
        double sideB = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter side C: ");
        double sideC = Convert.ToDouble(Console.ReadLine());

        if (IsValidTriangle(sideA, sideB, sideC))
        {
            if (sideA == sideB && sideB == sideC)
            {
                Console.WriteLine("This is an Equilateral triangle.");
            }
            else if (sideA == sideB || sideA == sideC || sideB == sideC)
            {
                Console.WriteLine("This is an Isosceles triangle.");
            }
            else
            {
                Console.WriteLine("This is a Scalene triangle.");
            }
        }
        else
        {
            Console.WriteLine("The provided sides do not form a valid triangle.");
        }
    }

    static bool IsValidTriangle(double a, double b, double c)
    {
        return (a + b > c) && (a + c > b) && (b + c > a);
    }
}

