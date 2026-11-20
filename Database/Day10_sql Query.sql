create database hcltraining;
use hcltraining;

create table Employee
(
empid int primary key,
empName varchar(20),
emp_phone int
);


 -- declare is a keyword to declare the variable...............

declare   @age int;

set @age=10;

print @age;

-- conditional statement .................

declare @Myage int;
set @Myage =12
if @Myage<20
begin 
 print 'Not eligible'
end
else
begin
  print 'Good '
end


-- Looping statement ...................

declare @Mycounter int;
set @Mycounter=0;
while @Mycounter<=10
begin 
  print @Mycounter
  set @Mycounter=@Mycounter+1
end

-- Functions in databse ..................................
-- databse ka function overload nhi ho sakta
-- database ka function must return value
-- It does not suppport polymorphism.

create function mywork()
returns int
as 
begin 
 return 20
end

-- function calling
-- ms provide a object to call functions (dbo)

print dbo.mywork()
print dbo.mywork()






-- function alteration..............

alter function mywork()
returns int
as 
begin 
 return 50
end




print dbo.mywork()




-- Palindrom program with parameters
-- in function parameters , declare keyword is not allowed
create function palindrom(@val int)  
returns int
as 
begin 
   return @val;
end


print dbo.palindrom(4)

-- varchar functions...................................

alter function myname()  
returns varchar(10)
as 
begin 
   return  'Shiwansh';
end


print dbo.myname()