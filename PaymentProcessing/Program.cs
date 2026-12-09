using System;
using System.Collections.Generic;
namespace PaymentProcessing
{
    class Program
    {
        static void Main(string[] args)
        {
            List<PaymentProcessor> paymentProcessors = new List<PaymentProcessor>
            {
                new CreditCardProcessor(100.00m),
                new PayPalProcessor(50.00m),
               
            };

            foreach (var processor in paymentProcessors)
            {
                processor.ProcessPayment();
                processor.printReceipt();
                Console.WriteLine("--------");
            }
        }
    }
}