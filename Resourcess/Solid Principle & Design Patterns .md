S- single Responsibility principle
O- open/closed principle
L- Liskov substitution principle
I- Interface segregation principle
D- Dependency Inversion principle

_________________________________________________________

SOLID is a set of five object oriented design principle used to make software 
a)- Easy to maintain
b)- Flexible
c)- Easy to extend
d)- Loosely coupled
e)- Easy to test
f)- Less affected by changing requirements
_____________________________________________________

Single Responsibility principle:-

1. A class should focus on one specefic responsibility.
2. SRP does not mean that a class can contain one methods, we can have multiple related methods.


why we need SRP:-

As an application grows,putting any unrelated responsibility into one class makes the code deficult to manage and understood and resultant poor test, poor maintainance.

Ex:-

Any code snippet for violation of SRP:-

public class EmployeeService
{

  public void AddEmployee(Employee employee)
  {

  }


  public void SendEmail(Employee employee)
  {

  }

  public void GenerateReportGeneration(Employee employee)
  {

  }
}

Reason:-
This class contains several unrelated responsibility like sendEmail,reportGen,AddEmp to database.
Therefore we have multiple reason to change and violation SRP.


Solution:-

Yes we have implemented SRP in our .Net application.

like ,

A Controller, should handlle only Http request,
Service layer only focus for business logic
Repository only focus for data acces logic.

C:\Users\shiwa\Desktop\HCL Training\Projects\DummyProject

----------------------------------------------------------------------------------------

Open - Close Principle:-

1. Software entities should be open for extension but closed for modification.
2. Open for extensions means , new behavior can be added .
3. Closed for modifications means , we  should avoid un-necessary chnages in existing module.


Ex->

problem:-

public double calculateDiscount(String type,double amount)
{
  if(type =="regular")
  {
    return 0.1 * amount;
  }
}


Every new customer type requires modification,of existing methods.
As the no of types grows , then methods become harder to maintain and test.
This is a common design problem that ocp helps to avoid.


Solution:-

public interface IDiscount{

  public double calculateDiscount(String type,double amount);
}


public class Regular:IDiscount{

public double calculateDiscount(String type,double amount)=> amount* 0.2;

}

public class Platinum:IDiscount{

  public double calculateDiscount(String type,double amount)=> amount* 0.5;
  
}


RealWold Example:-
OCP is useful for ,payment providers likes phonepay,Gpay,Bhim upi.

Benefits:-
1. Easier extension for existing application.

----------------------------------------------------------------

The  Liskov Subsitutable Principle(LSP) in C# :-

/*

***Note*** 

Liskov Substitution Principle states that objects of a derived class should be usable wherever objects of the base class are expected without breaking the program's correctness. A child class does not need to override every method of its base class. In EF Core, DummyProjectDbContext inherits from DbContext and can use its inherited functionality while overriding only the methods that require customization. This is consistent with LSP as long as the derived context preserves the expected behavior of DbContext.



*/



1. Objects of a superclass should be replaceable with objects of a subclass without affecting the correctness of the program.
2. In simpler terms, derived classes must be substitutable for their base classes without altering the expected behavior of the program. LSP ensures that a class hierarchy is designed in a way that promotes reusability and reliability.

Key Aspects of LSP

Behavioral Consistency: Subclasses must adhere to the behavior defined by their base classes.
No Surprises: A subclass should not override or weaken any functionality of the base class.
Contracts: Subclasses should honor the "contract" (e.g., preconditions and postconditions) established by the base class.
Violating LSP often leads to fragile code that is hard to maintain or extend.

Bad Code :-

public class Rectangle
{
    public virtual double Width { get; set; }
    public virtual double Height { get; set; }

    public double GetArea() => Width * Height;
}

public class Square : Rectangle
{
    public override double Width
    {
        set { base.Width = base.Height = value; }
    }

    public override double Height
    {
        set { base.Width = base.Height = value; }
    }
}

public class LSPViolationDemo
{
    public static void Main()
    {
        Rectangle rectangle = new Square(); // Substitution occurs here
        rectangle.Width = 4;
        rectangle.Height = 5; // Expecting Width=4 and Height=5 for a rectangle

        Console.WriteLine($"Area: {rectangle.GetArea()}"); // Output: 25, not 20!
    }
}


What's Wrong? ❌
Substituting Square for Rectangle violates expectations. A rectangle can have different widths and heights, but a square enforces equal sides. The GetArea result is incorrect in this context.


Good Code :-

public abstract class Shape
{
    public abstract double GetArea();
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public override double GetArea() => Width * Height;
}

public class Square : Shape
{
    public double SideLength { get; set; }

    public override double GetArea() => SideLength * SideLength;
}

public class LSPAdherenceDemo
{
    public static void Main()
    {
        Shape rectangle = new Rectangle { Width = 4, Height = 5 };
        Shape square = new Square { SideLength = 4 };

        Console.WriteLine($"Rectangle Area: {rectangle.GetArea()}");
        Console.WriteLine($"Square Area: {square.GetArea()}");
    }
}



Why This Works?

Both Rectangle and Square derive from Shape, but they operate independently, adhering to their specific behaviors.
LSP is preserved because the substitution respects each class's expected behavior.


Benefits of Following LSP:-

Improved Reusability: Subclasses work seamlessly with existing code.
Ease of Testing: Code that adheres to LSP is predictable and easier to test.
Enhanced Maintenance: Clear boundaries between classes make debugging and extending functionality straightforward.




The Interface Segregation Principle(ISP) in C#

What is ISP?
Definition: A client should not be forced to implement an interface it does not use.

Large interfaces should be divided into smaller, focused interfaces. A class should implement only the capabilities relevant to it.

Problem: A Large Interface ❌
Consider an interface containing eating, flying, and swimming behaviors.
public interface IAnimal
{
    void Eat();
    void Fly();
    void Swim();
}


Now a dog must implement all three methods, even though it cannot fly.
public class Dog : IAnimal
{
    public void Eat()
    {
        Console.WriteLine("Dog is eating...");
    }

    public void Fly()
    {
        throw new NotSupportedException(
            "Dogs cannot fly."
        );
    }

    public void Swim()
    {
        Console.WriteLine("Dog is swimming...");
    }
}


Why does it violate ISP?

Dog is forced to implement Fly(), a method it does not need. The class contains an unsupported method merely because the interface requires it.
Solution: Create Smaller Interfaces ✅
Step 1: Separate the capabilities
public interface IEater
{
    void Eat();
}

public interface IFlyer
{
    void Fly();
}

public interface ISwimmer
{
    void Swim();
}


Step 2: Implement only relevant interfaces
public class Dog : IEater, ISwimmer
{
    public void Eat()
    {
        Console.WriteLine("Dog is eating...");
    }

    public void Swim()
    {
        Console.WriteLine("Dog is swimming...");
    }
}


public class Bird : IEater, IFlyer
{
    public void Eat()
    {
        Console.WriteLine("Bird is eating...");
    }

    public void Fly()
    {
        Console.WriteLine("Bird is flying...");
    }
}


public class Fish : IEater, ISwimmer
{
    public void Eat()
    {
        Console.WriteLine("Fish is eating...");
    }

    public void Swim()
    {
        Console.WriteLine("Fish is swimming...");
    }
}


Each class now implements only the interfaces representing its capabilities.
Benefits of ISP
- No unnecessary methods: Classes do not implement irrelevant behavior.
- Maintainability: Smaller interfaces are easier to understand and modify.
- Flexibility: Changes to one capability interface are less likely to affect unrelated classes.
- Testability: Dependencies can be kept small and focused.
To-do: Break large interfaces into capability-specific interfaces and remove methods that force implementations to provide irrelevant behavior.



Dependency Inversion Principle (DIP):-


What is DIP?
Definition: High-level modules should not depend directly on low-level modules. Both should depend on abstractions.

Abstractions should not depend on implementation details; implementation details should depend on abstractions.

In simple terms, business logic should depend on an interface or abstraction rather than being tightly coupled to a particular implementation.
Problem: Direct Dependency on a Concrete Class ❌
Consider a notification service that directly creates an email sender.
public class EmailSender
{
    public void SendEmail()
    {
        Console.WriteLine("Sending email...");
    }
}

public class NotificationService
{
    private readonly EmailSender _emailSender;

    public NotificationService()
    {
        _emailSender = new EmailSender();
    }

    public void Notify()
    {
        _emailSender.SendEmail();
    }
}


Why does it violate DIP?

NotificationService depends directly on EmailSender.

If the application needs SMS notifications instead, the high-level service must be modified to use another concrete class. This creates tight coupling between business logic and the implementation.
Solution: Depend on an Abstraction ✅
Step 1: Create an interface
public interface IMessageSender
{
    void Send();
}


Step 2: Implement the interface
public class EmailSender : IMessageSender
{
    public void Send()
    {
        Console.WriteLine("Sending email...");
    }
}


public class SmsSender : IMessageSender
{
    public void Send()
    {
        Console.WriteLine("Sending SMS...");
    }
}


Step 3: Inject the abstraction
public class NotificationService
{
    private readonly IMessageSender _messageSender;

    public NotificationService(IMessageSender messageSender)
    {
        _messageSender = messageSender;
    }

    public void Notify()
    {
        _messageSender.Send();
    }
}


Step 4: Use dependency injection manually
public class Program
{
    public static void Main()
    {
        IMessageSender sender = new EmailSender();

        NotificationService service =
            new NotificationService(sender);

        service.Notify();
    }
}


To switch to SMS, only the selected implementation changes:
IMessageSender sender = new SmsSender();

NotificationService service =
    new NotificationService(sender);

service.Notify();


NotificationService does not need to change.
Benefits of DIP
- Loose coupling: High-level logic is independent of concrete implementations.
- Flexibility: Implementations can be replaced more easily.
- Testability: Mock implementations can be supplied during unit testing.
- Maintainability: Changes to implementation details are less likely to affect business logic.
To-do: Introduce abstractions for dependencies that may vary. Inject them through constructors instead of creating concrete dependencies inside high-level classes.





