namespace IfElseExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter a value :");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("enter b value :");
            int b = int.Parse(Console.ReadLine());
            if (a > b)
            {
                Console.WriteLine("a is greater than b");
            }
            else if (a < b)
            {
                Console.WriteLine("b is greater than a");
            }
            else
            {
                Console.WriteLine("a&b both the values are equal");
            }

            Console.ReadKey();

        }
    }
}
