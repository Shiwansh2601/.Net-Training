What are the rules in XUnit to apply test Case:
1. If any class wants to apply the testcases for any other application.
2. 


what is Fact?
[Fact] tells xUnit: "Run this test as-is, with no parameters, to verify that a specific scenario always works."

2. Unit test is based on three principle 
   AAA Principle:
   1st A ---> Arrange 
   1st A ---> act       
   1st A ---> Assert


The AAA (Arrange-Act-Assert) Principle is a standard pattern for structuring unit tests into three clean, sequential steps:

Arrange: Set up everything needed for the test (create objects, initialize variables, prepare mock data).

Act: Execute the specific method or behavior you want to test.

Assert: Verify that the action produced the expected result.