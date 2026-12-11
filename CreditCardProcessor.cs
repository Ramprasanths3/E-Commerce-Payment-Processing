namespace PaymentProcessing;

public class CreditCardProcessor(decimal amount) : PaymentProcessor(amount)
{
    public override void ProcessPayment()
    {
        Console.WriteLine("Credit Card Authorization Successful");
    }
}
