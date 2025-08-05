using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World from Docker!");
            Console.WriteLine($"Running on .NET {Environment.Version}");
            Console.WriteLine($"OS: {Environment.OSVersion}");
            
            if (args.Length > 0 && args[0] == "--linq")
            {
                LinqSample.RunSample();
            }
            else
            {
                Console.WriteLine("\nTip: Run with '--linq' argument to see LINQ sample");
                Console.WriteLine("Example: dotnet run -- --linq");
            }
        }
    }
}