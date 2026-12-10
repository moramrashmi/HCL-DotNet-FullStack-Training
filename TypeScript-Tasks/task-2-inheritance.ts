export {};
// Parent Class
class Person {

    name: string;

    constructor(name: string) {
        this.name = name;
    }

    displayName() {
        console.log("Name: " + this.name);
    }
}

// Child Class
class Student extends Person {

    rollNo: number;

    constructor(name: string, rollNo: number) {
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
