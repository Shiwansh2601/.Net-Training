What is code Coverage?

Code Coverage is Software testing metrics , that tells us how much of your source code is executed. when we run our test.

ex:- 
Suppose in our EmployeeLibrary , we have  20 functions , and if write the test case for only 10 functions then code Coverage will be 50%.

To implement Code coverage we need this library tool :-

dotnet tool install --global dotnet-reportgenerator-globaltool

Library :-

dotnet add EmployeeLibrary.Tests package coverlet.collector

commands to test:-

dotnet test --collect:"XPlat Code Coverage"


For report Generate:-

reportgenerator "-reports:EmployeeLibrary.Tests/TestResults/**/coverage.cobertura.xml" "-targetdir:CoverageReport"