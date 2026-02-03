using System;

public class Payment
{
    public double Amount { get; set; }
    public string Currency { get; set; }
    public virtual void ProcessPayment() => Console.WriteLine("Processing generic payment");
}

public class CreditCardPayment : Payment
{
    public string CardNumber { get; set; }
    public override void ProcessPayment() => Console.WriteLine($"Paying {Amount} with Card {CardNumber}");
}

public class PayPalPayment : Payment
{
    public string Email { get; set; }
    public override void ProcessPayment() => Console.WriteLine($"Paying {Amount} via PayPal ({Email})");
}