namespace PaymentProcessing;

public class PayPalProcessor(decimal amount) : PaymentProcessor(amount)
{
    public override void ProcessPayment()
    {
        Console.WriteLine("PayPal Login Verification Successful");
    }
}
