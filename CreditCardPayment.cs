using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning
{
    internal class CreditCardPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Credit Card Payment processed: {amount}");
        }
    }
}
