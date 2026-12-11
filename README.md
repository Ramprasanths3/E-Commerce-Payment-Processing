<<<<<<< HEAD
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
=======
# E-Commerce-Payment-Processing
# Module 1 - E-Commerce Payment Processing System

## Description

A C# console-based E-Commerce Payment Processing System demonstrating Object-Oriented Programming (OOP) concepts using abstraction, inheritance, encapsulation, and runtime polymorphism. Supports Credit Card and PayPal payment processing with separate payment execution logic and receipt generation.

## Technologies

- C#
- .NET
- Visual Studio

## Project Structure

- `PaymentProcessor.cs` - Abstract base class containing the payment amount, abstract payment method, and receipt generation.
- `CreditCardProcessor.cs` - Credit Card payment implementation.
- `PayPalProcessor.cs` - PayPal payment implementation.
- `Program.cs` - Main application demonstrating dynamic polymorphism.

## OOP Concepts

- **Abstraction** - Uses an abstract PaymentProcessor class.
- **Encapsulation** - Uses a protected Amount property.
- **Inheritance** - CreditCardProcessor and PayPalProcessor inherit from PaymentProcessor.
- **Polymorphism** - Uses a common PaymentProcessor reference to execute different payment methods.
- **Method Overriding** - Each derived class provides its own ProcessPayment() implementation.

## Application Workflow

1. Create Credit Card and PayPal payment objects.
2. Store both objects in a List of PaymentProcessor.
3. Execute ProcessPayment() using dynamic polymorphism.
4. Generate payment receipts using PrintReceipt().

## Sample Output

```text
Credit Card Authorization Successful
Payment Amount: 1000
--------------------
PayPal Login Verification Successful
Payment Amount: 2000
--------------------
```

## Learning Outcome

Successfully implemented an E-Commerce Payment Processing System using C# and demonstrated the fundamental OOP concepts required for .NET application development.
>>>>>>> 27e87f5a40fcdc6d7041f05a6ac78b3bcdb3fbb0
