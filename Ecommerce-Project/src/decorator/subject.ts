function course(target: Function) {
    console.log("Course Decorator executed...");
    console.log("Class Name:", target);
}

@course
export class Subject {
    name: string;

    constructor(name: string) {
        this.name = name;
        console.log("Subject Object created");
    }
}

// Main code
let s1 = new Subject("TypeScript");

console.log(s1);