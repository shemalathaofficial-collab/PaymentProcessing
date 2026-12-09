using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentProcessing
{
    public abstract class PaymentProcessor
    {
        protected decimal amount { get; set; }

        public PaymentProcessor(decimal amount)
        {
            this.amount = amount;
        }  

        public abstract void ProcessPayment();

        public void printReceipt()
        {
            Console.WriteLine($"Payment of {amount:C} has been processed.");
        }
    }
}
