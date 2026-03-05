using System;
using System.Collections.Generic;
using System.Text;

namespace DelegatePrc
{
    public class FileLogger : ILog
    {
        public void Log(string message)
        {
            Console.WriteLine($"[FileLogger] {message} (logged to file)");
        }
    }
}
