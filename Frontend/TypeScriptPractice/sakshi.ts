import { Employee } from "./Employee.js";

class Sakshi{

  Name():void{
        let employee:Employee=new Employee();
       console.log( employee.AssignAge());
  }
}

let obj:Sakshi=new Sakshi();
obj.Name();