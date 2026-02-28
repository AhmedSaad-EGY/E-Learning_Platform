using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning
{
    internal sealed class PlatformLogger
    {
        public void log(string message)
        {
            Console.WriteLine($"[LOG] {DateTime.Now}: {message}");
        }
    }
}
