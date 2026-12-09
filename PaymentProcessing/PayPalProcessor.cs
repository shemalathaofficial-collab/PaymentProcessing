using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentProcessing
{
    public class PayPalProcessor: PaymentProcessor
    {
        public PayPalProcessor(decimal amount) : base(amount)
        {
        }
        public override void ProcessPayment()
        {
            Console.WriteLine($"Processing PayPal payment of {amount:C}.");
            // Add logic to process PayPal payment
            Console.WriteLine("PayPal payment authorized successfully.");
        }
    
    }   
}
