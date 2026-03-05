using System;
using System.Collections.Generic;
using System.Text;

namespace DelegatePrc
{
    public class Publisher
    {
        public event Action<string> LogMessage;
        public void Publish(string message)
        {
            LogMessage?.Invoke(message);
        }
    }

    public class  Program
    {
        static void Main(string[] args) 
        {
            Publisher publisher = new Publisher();
            var conObj = new ConsoleLogger();
            var fileObj = new FileLogger();
            var dbObj = new DBLogger();

            publisher.LogMessage += conObj.Log;
            publisher.LogMessage += fileObj.Log;

            publisher.Publish("Hello, World!");

            publisher.LogMessage -= conObj.Log;
            publisher.Publish("Hello, World2!");

            publisher.LogMessage += dbObj.Log;
            publisher.Publish("Hello, World3!");
            Console.ReadKey();
        }
    }
}
