using System;

namespace Lab2
{
    public class Logger
    {
        public void Log(string level, string message)
        {
            Console.WriteLine($"{level}: {message}");
        }
    }
}

