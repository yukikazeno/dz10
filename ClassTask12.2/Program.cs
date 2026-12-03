namespace ClassTask12
{
    class Program
    {
        static void Main(string[] args)
        {
            Rational exampleNumber1 = new Rational(2, 4);
            Rational exampleNumber2 = new Rational(3, 4);

            Console.WriteLine($"a = {exampleNumber1}, b = {exampleNumber2}");

            Console.WriteLine($"a + b = {exampleNumber1 + exampleNumber2}");
            Console.WriteLine($"a * b = {exampleNumber1 * exampleNumber2}");
            Console.WriteLine($"b % a = {exampleNumber2 % exampleNumber1}");
            exampleNumber1++;
            Console.WriteLine($"После a++: {exampleNumber1}");

            Console.WriteLine($"a > b: {exampleNumber1 > exampleNumber2}");
            Console.WriteLine($"a == b: {exampleNumber1 == exampleNumber2}");

            Rational fromInt = 5;
            float toFloat = (float)exampleNumber2;
            Rational fromFloat = (Rational)0.25f;

            Console.WriteLine($"Из int: {fromInt}, в float: {toFloat}, из float: {fromFloat}");
        }
    }
}