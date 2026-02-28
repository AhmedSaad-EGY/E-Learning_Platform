using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning
{
    internal interface IPayment
    {
        void ProcessPayment(decimal amount);
    }
}
