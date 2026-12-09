using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentProcessing
{
    internal class CreditCardProcessor:PaymentProcessor
    {
       public CreditCardProcessor(decimal amount) : base(amount)
        {
        }
        public override void ProcessPayment()
        {
            Console.WriteLine($"Processing credit card payment of {amount:C}.");
            // Add logic to process credit card payment
            Console.WriteLine("credit card payment authorized successfully.");
        }
    
    }
}
