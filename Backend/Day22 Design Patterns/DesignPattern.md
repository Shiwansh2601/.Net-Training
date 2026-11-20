
What is Design Pattern.

1. Design pattern is a solution to solve the complexity of the application .
2. When we develop an eneterprise application ,and we have n number of classes and n number of objects. how we can associate all the objects togather to solve the program complexity, we need to go for design pattern.

Design pattern is categorised in three part.

a) Creational
b) Structural
c) Behavioural

Example:-

Employee(Structural pattern) obj(Behaviour pattern)=new(creational pattern) Employee(); 


1. Repository Pattern
2. Factory pattern --Creational
3. Singleton pattern -- Creational
4. Adapter pattern-- Structural

--------------------------------------------------------

Factory Pattern:-
1. Group of similar item and customer demands any particular item, so that how owner return single item to you is known as factory pattern.

Main Goal:-
Its purpose is to create objects without exposing object creation logic to the client.

Advantage:-
1. Reduce Time Complexity.
2. Improve memory Management.


summary:-
Instead of client directly creating different objects using new , a factory method decides which object should be created.


public class NotificationFactory
    {
        public static INotification Create(string type)
        {
             if (type == "SMS")
            return new SMS();

        if (type== "Email")
            return new Email();

        throw new ArgumentException("Invalid role");
        }
    }



 Singleton pattern:-

1. One object can used in many application.
2. One object is sufficient to handle multiple request.
3. If i talk about access modifier like private,public ,internal,protected in C# there are certain rules.
  a) Private ,Protected are not allowed before the class.(complile time error)
  b)Internal means in a same assembly/ application
  c) public means , multiple assembly/application, thats why refernce example(Real example taking refernce like .dll files)







Rules for Singleton:-

 1. Class should be public .
 2. Constructor should be private.(for instatiation control)
 3. There should be static function , which return the  object of that class.
 4. Return type will be definately be same class name of static type.


 Client ---> Request ---> Printer class --> return object of printer class.

 later on if same client request to printer class again then same object will be returned .

 This process is said to be singleton.


 Example:-Printer class.

 Because one printer is needed in multiple class.


 ## Adapter Design Pattern

Meaning: Adapter Pattern is used when two things cannot work together because they have different interfaces. We use an adapter to connect them.

### example:-

Imagine you have a mobile charger with a big plug, but your wall socket accepts a different type of plug.


You use a plug adapter to connect the charger to the socket. You don't need to change the charger or the socket.

In programming, an Adapter does the same thing. It helps two classes work together without changing their original code.

# 2. Use case in software

Suppose your application wants to print a document using a method called `Print()`, but an old printer class provides `PrintDocument()`.

The two interfaces don't match.

- Your application expects: `Print()`
- Old printer provides: `PrintDocument()`
- Solution: Create a `PrinterAdapter` that connects them.

This allows your application to use the old printer without modifying its original class.

# Benefits

- Code reusability: Use existing classes instead of rewriting them.
- Less modification: You can keep the original class unchanged.
- Easy integration: Connect third-party libraries or older systems to your application.
- Maintainability: Changes to the integration can often be handled inside the adapter.

# Remember this

The Adapter Pattern is a Structural Design Pattern.

Think of it as a translator:

- Two components speak different languages.
- The adapter translates between them.
- Both components can now work together.

One-line interview answer: The Adapter Pattern allows incompatible interfaces to work together by providing a bridge between them.