namespace ConsoleAppWeek1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            //Console.Write("Enter the radius: ");
            //double r = double.Parse(Console.ReadLine());
            //double d = 2 * r;

            //Console.WriteLine("Diameter is: " + d);

            int[] numbers = { 10, 20, 0, 30 };
            int total = 0;
            int count = numbers.Length;

            for (int i = 0; i < count; i++) // off-by-one error
            {
                total += numbers[i];
            }

            int average = total / count;
            Console.WriteLine("Average: " + average);
        }
    }
}
