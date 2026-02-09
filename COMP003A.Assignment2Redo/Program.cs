using System.Diagnostics.CodeAnalysis;

namespace COMP003A.Assignment2Redo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter First name: ");
            string firstname = Console.ReadLine();
            Console.Write("Enter Last name: ");
            string lastname = Console.ReadLine();
            Console.Write("Enter number 1: ");
            string number1 = Console.ReadLine();
            Console.Write("Enter number 2: ");
            string number2 = Console.ReadLine();
            Console.WriteLine($"");
            Console.WriteLine($"");
            Console.WriteLine($"sum = number1 + number2");
            Console.WriteLine($"average = (number1 + number2) / 2.0");
            Console.WriteLine($"difference = number1 - number2");
            Console.WriteLine($"product = number1 * number2");
            Console.WriteLine($"quotient = number1 / number2");

        }
    }
}
