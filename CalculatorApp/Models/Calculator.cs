using System.Security.Cryptography.X509Certificates;

namespace CalculatorApp.Models;

public class Calculator
{
    public char[] ValidInputs = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9'];

    public char[] ValidOperators = ['+', '-', '*', 'x', '/', '%', '='];

    public double Calculate(char input1, char operator1, char input2)
    {
        if (!ValidInputs.Contains(input1) || !ValidInputs.Contains(input2))
            throw new ArgumentException("Invalid input, not in valid inputs.");
        if (!ValidOperators.Contains(operator1)) throw new ArgumentException("Operator not in array of valid operators");

        var num1 = (double)input1 - '0';

        var num2 = (double)input2 - '0';

        switch (operator1)
        {
            case '+':
                return num1 + num2;
            case '-':
                return num1 - num2;
            case '*':
            case 'x':
                return num1 * num2;
            case '/':
                if (num2 == 0 && num1 != 0) return num2 / num1;
                if (num2 == 0 && num1 == 0) throw new DivideByZeroException("Cannot divide by zero");
                return num1 / num2;
            case '%':
                if (num2 == 0 && num1 != 0) return num2 * 100 / num1;
                if (num2 == 0 && num1 == 0) throw new DivideByZeroException("Cannot divide by zero");
                return num1 * 100 / num2;
            case '=':
                if (num1 == num2) return 1;
                return 0;
            default:
                throw new ArgumentException("Invalid operator called");
        }
    }
    public int Sum(int num1, int num2) => num1 + num2;

    public double Sum(double num1, double num2, double num3) => num1 + num2 + num3;
    public void PrintOutput(char input1, char operator1, char input2)
    {
        try
        {
            var result = Calculate(input1, operator1, input2);
            Console.WriteLine($"The result of the operation was: {result}");
        } catch (ArgumentException argEx)
        {
            Console.WriteLine(argEx.Message);
        } catch (DivideByZeroException divEx)
        {
            Console.WriteLine(divEx.Message);
        }
    }
}