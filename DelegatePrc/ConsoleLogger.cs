using System;
using System.Collections.Generic;
using System.Text;

namespace DelegatePrc
{
    public class ConsoleLogger : ILog
    {
        public void Log(string message)
        {
            Console.WriteLine($"[ConsoleLogger] {message}");
        }
    }
}
