using System;

class Program
{
    // Step 1: Declare delegate
    delegate int Operation(int a, int b);

    static void Main(string[] args)
    {
        // Step 2: Assign method using lambda expression
        Operation add = (x, y) => x + y;

        Operation multiply = (x, y) => x * y;

        // Step 3: Execute delegate
        int sum = add(10, 5);
        int product = multiply(10, 5);

        Console.WriteLine("Addition: " + sum);
        Console.WriteLine("Multiplication: " + product);

        // Step 4: Anonymous method using lambda
        Operation subtract = (x, y) => x - y;
        Console.WriteLine("Subtraction: " + subtract(10, 5));
    }
}