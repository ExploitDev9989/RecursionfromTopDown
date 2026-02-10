namespace Recursionfrominput
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number to count up to using recursion : ");
            Console.WriteLine("****************************************************\n");
            int n = int.Parse(Console.ReadLine());
            Console.Clear();
            printNumbers(n);
            
        }

        static void printNumbers(int n)
        {
            Console.WriteLine(n + " ");
            {
                if (n == 1)
                    return;

            }

            printNumbers(n - 1);
            
        }
    }
}
