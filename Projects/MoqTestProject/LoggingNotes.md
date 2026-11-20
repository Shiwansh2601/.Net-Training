1- What is Repository Pattern?
2- Can you Explain the Project Architecture?
3- Have you implemented Db first approach?
4- How will you implement scapefold command to create model and context?
__________________________________________________________________

Miscellaneous:-
1- Have you applied Dependency Injection or Not?
2- Can you explain the working of program.cs ?
3- How will you place connection string in appsettings.json file?
--------------------------------------------------------

1- Have you made any case study to implement repository pattern, whether one or two tables(relations)?
2- How you apply moq test in your project?

Assignment :
Build a new Project - College Management System
Now we have done departmentController....IDepartmentService.....DepartmentService.....IDepartmentRepository.....DepartmentRepository.....Context.......Database
Now we have done departmentController....IDepartmentService.....DepartmentService.....IDepartmentRepository.....DepartmentRepository.....Context.......Database

Assignment 2:-
Now apply repository pattern with relationship using Db first approach to perform all the operations for both controllers 

________________________________________________________________________________________________--

Additions:-

1- Model Validation
2- DTO
3- Mock Test, MOQ LIbrary
4- Code Coverage
5- Interface of DepartmentRepository is the data access layer
6- JWT (Token Authentication)
7- HYow you can manag thr log?-There are two frameworks to handle log:- (1-SeriLog)*, 2-Nlog
8- CICD Pipeline through DevOps..Versioning controllers
9- Fluent API Design Pattern (MOST imp)
10- Can u show where have you implemented DI?

___________________________________________________________________________________________________________
IMPORTANCE OF LOGGING 

1- Whenever we develop enterprise application in dotnet/any language Logging plays a major role because it maintains the information
    what is happening inside an appplication.
    eg:-
    a:- Application Started
    b:- Employee Found
    c:- Employee Not Found
    d:- Error Occured (most Recommended)

What Structured Logging 

It means storing Log information in named properties, so log can be easily searched and filtered.
eg:- EmployeeId, OrderId, RequestId, StatusCode
________________________________________________________________________________________________________________________________-
SERILOG:-

1. Serilog is a popular .NET logging Library especially useful for structured logging 
2. We can write logs to 
    a). Console 
    b). File(Most Recommend)
    c). Database 
    d). Monitoring System

Nlog 
1- It is a .NET Framework, it supports console, file, Database.

Levels of Logs:

From lowest to highest severity
1.Trace---Very detailed information
2.Debug---Debugging information
3.Information---Normal application activity
4.Warning---Something unusual happended
5.Error---An operation failed
6.Critical---Serious application failure

----------------------------

What should we log?

a.Important buisness operations
b.Errors and exceptions
c.Failed operations

What should not we log?

a.Access token
b.Connection string password
c.Credit card & debit card details
--------------------------------------------------------------
LOG Pipeline

Trace.....Debug......Information.......Warning........Error......Critical
--------------------------------------------------------------------------

What are the steps to implement serilog?

1- Install the serilog libraries.
2- Perform seriog configuration in program.cs
3- Register in middleware.(use,map,run), builder.....means registering all the dependencies
4- Now we have DepartmentRepository, EmployeeRepository and EntityFrameworkCore
5. We need identify in EmployeeRepository/DepartmentRepository,which function has major role.

Commands : Run in project folder

dotnet add package serilog.aspnetcore

dotnet add package serilog.sinks.console

dotnet add package serilog.sinks.file

