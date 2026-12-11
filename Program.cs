using PaymentProcessing;

List<PaymentProcessor> payments =
[
    new CreditCardProcessor(1000m),
    new PayPalProcessor(2000m)
];

foreach (PaymentProcessor payment in payments)
{
    payment.ProcessPayment();
    payment.PrintReceipt();
    Console.WriteLine("--------------------");
}
