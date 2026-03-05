using System;
using System.Collections.Generic;
using System.Text;

namespace DelegatePrc
{
    public class DBLogger : ILog
    {
        public void Log(string message)
        {
            Console.WriteLine($"[DBLogger] {message} (logged to database)");
        }
    }
}
