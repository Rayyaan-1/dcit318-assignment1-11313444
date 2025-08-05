using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        string input = Console.ReadLine();
        int age;

        if (int.TryParse(input, out age) && age >= 0)
        {
            int price = 0;

            if (age <= 12)
                price = 0;
            else if (age <= 17)
                price = 5;
            else if (age <= 59)
                price = 10;
            else
                price = 6;

            Console.WriteLine($"Your ticket price is: {price} GHS");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid age.");
        }
    }
}
