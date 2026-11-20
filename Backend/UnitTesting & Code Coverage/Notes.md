### 1. Create Folder & Solution                                                                                                                                  
                                                                                                                                                                   
  Navigate to your backend directory and create the Day 18 folder and the solution file:                                                                           
                                                                                                                                                                   
    # Create and move into the Day18 folder                                                                                                                        
    md Day18                                                                                                                                                       
    cd Day18                                                                                                                                                       
                                                                                                                                                                   
    # Create the Solution file named XUnitDemo (creates XUnitDemo.slnx)                                                                                            
    dotnet new sln -n XUnitDemo                                                                                                                                    
  ──────                                                                                                                                                           
  ### 2. Create the Projects                                                                                                                                       
                                                                                                                                                                   
  Create the Class Library and the xUnit Test Project:                                                                                                             
                                                                                                                                                                   
    # 1. Create the class library project                                                                                                                          
    dotnet new classlib -n EmployeeLibrary                                                                                                                         
                                                                                                                                                                   
    # 2. Create the xUnit test project                                                                                                                             
    dotnet new xunit -n EmployeeLibrary.Tests                                                                                                                      
  ──────                                                                                                                                                           
  ### 3. Connect Projects to the XUnitDemo Solution                                                                                                                
                                                                                                                                                                   
  Register both projects into XUnitDemo.slnx:                                                                                                                      
                                                                                                                                                                   
    # Add EmployeeLibrary to the solution                                                                                                                          
    dotnet sln add EmployeeLibrary/EmployeeLibrary.csproj                                                                                                          
                                                                                                                                                                   
    # Add EmployeeLibrary.Tests to the solution                                                                                                                    
    dotnet sln add EmployeeLibrary.Tests/EmployeeLibrary.Tests.csproj                                                                                              
  ──────                                                                                                                                                           
  ### 4. Connect EmployeeLibrary.Tests with EmployeeLibrary (Project Reference)                                                                                    
                                                                                                                                                                   
  For your tests in UnitTest1.cs to access EmployeeService and Employee, link the library to the test project:                                                     
                                                                                                                                                                   
    # Run from the Day18 root directory:                                                                                                                           
    dotnet add EmployeeLibrary.Tests reference EmployeeLibrary                                                                                                     
                                                                                                                                                                   
  (Or if you are already inside the EmployeeLibrary.Tests folder: dotnet add reference ../EmployeeLibrary/EmployeeLibrary.csproj)                                  
  ──────                                                                                                                                                           
  ### 5. Build and Run the Tests / Program                                                                                                                         
                                                                                                                                                                   
  Because EmployeeLibrary is a Class Library (.dll), it has no Main entry point for dotnet run. Instead, you execute it via unit tests:                            
                                                                                                                                                                   
    # Build the entire solution                                                                                                                                    
    dotnet build                                                                                                                                                   
                                                                                                                                                                   
    # Run all unit tests across the solution                                                                                                                       
    dotnet test                                                                                                                                                    
                                                                                                                                                                   
    # Run tests with detailed output (shows individual test passes/fails)                                                                                          
    dotnet test --logger "console;verbosity=detailed"                                                                                                              
  ──────                                                                                                                                                           
  │ Tip                                                                                                                                    
  │ If you also want an executable Console App (dotnet run) in this solution:                                                                                      
  │                                                                                                                                                                
  │   dotnet new console -n EmployeeApp                                                                                                                            
  │   dotnet sln add EmployeeApp/EmployeeApp.csproj                                                                                                                
  │   dotnet add EmployeeApp reference EmployeeLibrary                                                                                                             
  │   dotnet run --project EmployeeApp




  ------------------------------------------------------------------------------------


XUnit -> Unit Test

DepartmentRepository --> Mock test