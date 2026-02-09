using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;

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
            string input1 = Console.ReadLine();
            Console.Write("Enter number 2: ");
            string input2 = Console.ReadLine();
            Console.WriteLine($"Using concatenation:" + lastname + "," + firstname);
            Console.WriteLine($"Using interpolation: {lastname} , {firstname}");
            double number1 = double.Parse(input1);
            double number2 = double.Parse(input2);
            double sum = number1 + number2;
            double average = ((number1 + number2) / 2.0);
            double difference = number1 - number2;
            double product = number1 * number2;
            double quotient = number1 / number2;
            Console.WriteLine($"sum = {sum}");
            Console.WriteLine($"average = {average}");
            Console.WriteLine($"difference = {difference}");
            Console.WriteLine($"product = {product}");
            Console.WriteLine($"quotient = {quotient}");
            Console.Write($"{number1} > {number2}: ");
            Console.WriteLine(number1 > number2);
            Console.Write($"{number1} == {number2}: ");
            Console.WriteLine(number1 == number2);
            Console.Write($"{number1} != {number2}: ");
            Console.WriteLine(number1 != number2);
        }
    }
}
