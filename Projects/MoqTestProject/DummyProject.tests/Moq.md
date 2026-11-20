for Mock test implementation we have to install the library
   dotnet add package moq


step 2:- now we can go for mock test.
step 3:- Mock means object which act as the real object or give the behaviour of actual object .


step 4:- We ahve the repository pattern available in dummyproject based on the code first approach and we request pipeline for department control.

request pipeline:-

DepartmentController-->IDepartmentServices-->DepartmentServices-->IDepartmentRepository-->DepartmentRepository -->DummyProjectContext --> DB

Fake object for DepartmentRepository will be  requested by IDepartmentRepository