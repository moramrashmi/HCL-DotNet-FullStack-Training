
class Student {
    name: string;
    marks: number;

    constructor(name: string, marks: number) {
        this.name = name;
        this.marks = marks;
    }

    display() {
        console.log("Name:", this.name);
        console.log("Marks:", this.marks);
    }
}

// Creating object
let student1 = new Student("Rashmi", 90);

// Copying object reference
let student2 = student1;

console.log("Before changing:");

student1.display();

// Changing through student2
student2.marks = 95;

console.log("After changing:");

student1.display();
