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
        }
    }
}