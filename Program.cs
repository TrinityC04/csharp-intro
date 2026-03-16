using System.Collections.Concurrent;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.Write("Enter name: ");
            string name = Console.ReadLine();

            Console.Write($"Hello {name}");


            //2
            Console.Write("Enter the first whole number: ");
            string firstInput = Console.ReadLine();

            Console.Write("Enter the second whole number: ");
            string secondInput = Console.ReadLine();

            int output = Convert.ToInt32(firstInput) + Convert.ToInt32(secondInput);
            Console.WriteLine($"The answer: {output}");


            //3
            Console.Write("Item name: ");
            string itemName = Console.ReadLine() ?? "";

            Console.Write("Quantity: ");
            string qtyInput = Console.ReadLine() ?? "0";

            Console.Write("Price per Item: ");
            string priceInput = Console.ReadLine() ?? "";


            decimal price = decimal.Parse(priceInput);
            int quantity = int.Parse(qtyInput);

            decimal totalCost = quantity * price;

            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine($"Item: {itemName}\n Quantity: {quantity}\n Price: {price}\n Total: {totalCost}");
            Console.WriteLine("\n Thanks for shopping! ");

            //4
            Console.WriteLine("\"Hello, world\"");

            //5
            Console.WriteLine("1.Start \n2.Settings \n3.Exit");
        }
    }
}
