export class Employee{

   age:number;
  constructor()
  {
       this.age=21;
       console.log(this.age);
  }

  AssignAge():number{
    this.age=34;
    return this.age;
  }
}


