namespace HomeTask121
{
    class Program
    {
        static void Main(string[] args)
        {
            Complex exampleNum1 = new Complex(3, 4);
            Complex exampleNum2 = new Complex(1, -2);
            Complex copyExampleNum1 = new Complex(3, 4);

            Console.WriteLine($"z1 = z3 = {exampleNum1}");
            Console.WriteLine($"z2 = {exampleNum2}");

            Console.WriteLine($"\nz1 + z2 = {exampleNum1 + exampleNum2}");
            Console.WriteLine($"z1 - z2 = {exampleNum1 - exampleNum2}");
            Console.WriteLine($"z1 * z2 = {exampleNum1 * exampleNum2}");

            Console.WriteLine($"\nz1 == z3: {exampleNum1 == copyExampleNum1}");
            Console.WriteLine($"z1 != z2: {exampleNum1 != exampleNum2}");
            Console.WriteLine($"z1.Equals(z3): {exampleNum1.Equals(copyExampleNum1)}");

            Console.ReadKey();
        }
    }
}
