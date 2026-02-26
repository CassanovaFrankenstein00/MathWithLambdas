namespace MathWithLambdas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter two numbers to perform math operations on:");
            double n1 = int.Parse(Console.ReadLine());
            double n2 = int.Parse(Console.ReadLine());
            var sum = (double n1, double n2) => n1 + n2;
            Console.WriteLine($"The sum of {n1} and {n2} is {sum(n1,n2)}.");
            var product = (double n1, double n2) => n1 * n2;
            Console.WriteLine($"The product of {n1} and {n2} is {product(n1, n2)}.");
            var smaller = (double n1, double n2) => n1 < n2 ? n1 : n2;
            Console.WriteLine("The smaller of the two numbers is " + smaller(n1, n2) + ".");
        }
    }
}
