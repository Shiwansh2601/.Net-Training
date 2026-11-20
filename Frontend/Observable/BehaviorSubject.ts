import { BehaviorSubject } from "rxjs";



const DivyaMessage=new BehaviorSubject<string>("Completed C# backend");  //


/*
DivyaMessage.subscribe(
  {
       next:(data:string)=>{
        console.log("Subscriber 1: ",data);
       },
       complete:()=>{

        console.log("Subscriber 1 complete");
       }
  }
)



DivyaMessage.subscribe(
  {
       next:(data:string)=>{
        console.log("Subscriber 2: ",data);
       },
       complete:()=>{

        console.log("Subscriber 2 complete");
       }
  }
)
*/


DivyaMessage.next("Learning Javascripts...");




DivyaMessage.subscribe(
  {
       next:(data:string)=>{
        console.log("Subscriber 3: ",data);
       },
       complete:()=>{

        console.log("Subscriber 3 complete");
       }
  }
)


/*
DivyaMessage.next("Learning Typescript...");



DivyaMessage.subscribe(
  {
       next:(data:string)=>{
        console.log("Subscriber 4: ",data);
       },
       complete:()=>{

        console.log("Subscriber 4 complete");
       }
  }
)


DivyaMessage.next("Learning angular...");



*/