namespace Day1_Assignment_GA
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*
             Assignment 1: Simple Greeting Program
            •	Task: Write a C# program that asks the user for their name and then prints a greeting message.
            •	Instructions:
            1.	Ask the user to enter their name using Console.ReadLine().
            2.	Print a message that says, "Hello, [name]! Welcome to the C# course."
            Expected Outcome:
            •	Input: Ahmed
            •	Output: Hello, Ahmed! Welcome to the C# course.
             */

            Console.WriteLine("Enter your name: ");
            string name = Console.ReadLine();

            Console.WriteLine($"Hello, {name} !Welcome to the C# course.");


            /*
            Assignment 2: Basic Arithmetic Operations
           •	Task: Write a program that takes two numbers as input from the user and outputs their sum, difference and product
           •	Instructions:
           1.	Ask the user to input two numbers.
           2.	Perform addition, subtraction, multiplication, and division on those numbers.
           3.	Display the results.
           Expected Outcome:
           •	Input: 10 and 5
           •	Output:
            Sum: 15
            Difference: 5
           Product: 50
            */

            Console.WriteLine("Enter first number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter second number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            int sum = num1 + num2;
            int difference = num1 - num2;
            int product = num1 * num2;

            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Difference: {difference}");
            Console.WriteLine($"Product: {product}");

            /*
             Assignment 3: Age Calculator
             •	Task: Write a program that asks the user for their birth year and calculates their age based on the current year.
             •	Instructions:
             1.	Ask the user to input their birth year.
             2.	Subtract the birth year from the current year (e.g., 2024).
             3.	Print the user's age.
             Expected Outcome:
             •	Input: 1990
             •	Output: You are 34 years old.         
             */

            Console.WriteLine("Enter your birth year: ");
            int birthYear = Convert.ToInt32(Console.ReadLine());
            int currentYear = DateTime.Now.Year;
            int age = currentYear - birthYear;
            Console.WriteLine(age >= 0
                ? $"You are {age} years old."
                : "The birth year you entered is in the future.");

            /*
             Assignment 4: Temperature Converter
             Objective: Combine input, processing, and output for a practical problem.
           •	Task: Create a program that converts a temperature given in Celsius to Fahrenheit.
           •	Formula: F=C × (9/5) + 32 
           •	Instructions:
           1.	Ask the user to enter the temperature in Celsius.
           2.	Use the formula to convert it to Fahrenheit.
           3.	Display the temperature in Fahrenheit.
            Expected Outcome:
           •	Input: 25
          •	Output: 25 degrees Celsius is 77 degrees Fahrenheit.
            */

            Console.WriteLine("Enter temperature in Celsius: ");
            double celsius = Convert.ToDouble(Console.ReadLine());
            double fahrenheit = celsius * (9.0 / 5.0) + 32.0;
            Console.WriteLine(
                $"{celsius} degrees Celsius is {fahrenheit} degrees Fahrenheit.");
            
        }
    }
}
