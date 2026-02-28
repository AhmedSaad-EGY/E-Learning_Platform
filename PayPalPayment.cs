using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning
{
    internal class PayPalPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"PayPal Payment processed: {amount}");
        }
    }
}
