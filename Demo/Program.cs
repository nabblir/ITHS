namespace Demo
{
    internal class Program
    {
        public static void Test(int Number, string String, float Float)
            {
            Console.Write(String);
            Console.WriteLine(Float);
            Console.WriteLine(Number);
            }
        
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Test(123, "Hej", 0.25f);
        }


        }
}
