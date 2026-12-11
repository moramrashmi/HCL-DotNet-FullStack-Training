export {};
// Parent Class
class Person {
    name;
    constructor(name) {
        this.name = name;
    }
    displayName() {
        console.log("Name: " + this.name);
    }
}
// Child Class
class Student extends Person {
    rollNo;
    constructor(name, rollNo) {
        super(name);
        this.rollNo = rollNo;
    }
    displayDetails() {
        console.log("Roll Number: " + this.rollNo);
    }
}
// Creating Object
let student1 = new Student("Rashmi", 101);
student1.displayName();
student1.displayDetails();
//# sourceMappingURL=task-2-inheritance.js.map