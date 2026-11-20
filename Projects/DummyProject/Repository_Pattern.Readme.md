1. What is Repository Pattern?
2. Can You explain the project Architecture?
3. have you implemented DBfirst Approach?
4. How you implement scaffold commands to create models and context?

Miscellaneous:-

1. Have you applied dependancy injections in your project or not?
2. can you explain the working of program.cs ?
3. How you will place connection string in appsettings.json file?
--------------------------------------------------------------------------------

1. Have You made any case study to implement repository pattern, whether one or two tables(relations*)?
2. How you will apply test in your project?
3. Explain OnModelCreating in next session



---------------------------------------------------------------------------------------------------------
............................................Reply..................................................

Repository Pattren:-

1. This is a software design pattern used to separate data access logic from business logic.
2. It provides a dedicated abstraction called a repository so that application performs operations such as 

     a) Insert
     b) Retrieve
     c) Update
     d) search
     e) Delete

3. The business logic layer does not directly communicate with the databse or DbContext.
   instead it communicate with a repository interface and the repository responsible for communicating with database.

-----------------------------------------------------------------------------------------------------

Repository pattern act as an abstraction layer between the application/business logic and the data source.



----------------------------------------------------------------------------------------------------

Connection String:- 

use this :
Configuration files (appsettings.json), CLI tools (dotnet ef), or SSMS dialogs


Server=(localdb)\MSSQLLocalDB;Database=DummyProject;Trusted_Connection=True;TrustServerCertificate=True;

------------------------------------------------------------------------------------------------

My Connection string:-

"Server=(localdb)\\MSSQLLocalDB;Database=DummyProject;Trusted_Connection=True;TrustServerCertificate=True;";

use this :

inside C# source code (e.g., Program.cs or DbContext.OnConfiguring)

Scaffold Commands:-

dotnet ef dbcontext scaffold "Server=(localdb)\MSSQLLocalDB;Database=DummyProject;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -o Models


Steps:-
1. We have to use scaffold command.
2. Models folder will have two files.
3. Remove partial scope before class.
4. 



----------------------------------------------------------
dotnet add package Swashbuckle.AspNetCore  --->