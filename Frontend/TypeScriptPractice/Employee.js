export class Employee {
    age;
    constructor() {
        this.age = 21;
        console.log(this.age);
    }
    AssignAge() {
        this.age = 34;
        return this.age;
    }
}
