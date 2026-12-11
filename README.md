# Module 1 - E-Commerce Payment Processing System

## Description
A C# console-based E-Commerce Payment Processing System demonstrating abstraction, inheritance, encapsulation, and runtime polymorphism. It includes Credit Card and PayPal payment processors and receipt generation.

## Technologies
- C#
- .NET 10
- Visual Studio

## Project Structure
- `PaymentProcessor.cs` - Abstract base class with Amount, ProcessPayment(), and PrintReceipt().
- `CreditCardProcessor.cs` - Credit Card payment implementation.
- `PayPalProcessor.cs` - PayPal payment implementation.
- `Program.cs` - Demonstrates dynamic polymorphism using a List<PaymentProcessor>.

## OOP Concepts
- Abstraction
- Encapsulation
- Inheritance
- Method overriding
- Runtime polymorphism

## Run
Open `Module01_PaymentProcessing.csproj` in Visual Studio and press Ctrl+F5.

Or run `dotnet run` from this folder.

## Expected Output
```text
Credit Card Authorization Successful
Payment Amount: 1,000.00
--------------------
PayPal Login Verification Successful
Payment Amount: 2,000.00
--------------------
```
