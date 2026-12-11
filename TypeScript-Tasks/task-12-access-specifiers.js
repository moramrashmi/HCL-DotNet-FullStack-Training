export {};
class Student {
    name = "Rashmi";
    marks = 95;
    college = "SRGEC";
    displayDetails() {
        console.log("Name:", this.name);
        console.log("Marks:", this.marks);
        console.log("College:", this.college);
    }
}
class Result extends Student {
    showCollege() {
        console.log("College:", this.college);
    }
}
const student = new Student();
console.log("Name:", student.name);
// Private property cannot be accessed outside the class.
// console.log(student.marks);
// Protected property cannot be accessed outside the class.
// console.log(student.college);
student.displayDetails();
const result = new Result();
result.showCollege();
//# sourceMappingURL=task-12-access-specifiers.js.map