// See https://aka.ms/new-console-template for more information
using CalculatorApp.Models;

Console.WriteLine("Hello, World!");
var calculator = new Calculator();
calculator.Sum(1, 2, 4);


Console.WriteLine("Type the first number:");
var num1 = Console.ReadKey().KeyChar;
Console.WriteLine();

Console.WriteLine("Type the operator");
var operator1 = Console.ReadKey().KeyChar;
Console.WriteLine();

Console.WriteLine("Type the second number:");
var num2 = Console.ReadKey().KeyChar;
Console.WriteLine();


calculator.PrintOutput(num1, operator1, num2);