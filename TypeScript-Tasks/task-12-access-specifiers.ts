
export {};

class Student {

    public name: string = "Rashmi";

    private marks: number = 95;

    protected college: string = "SRGEC";

    public displayDetails(): void {
        console.log("Name:", this.name);
        console.log("Marks:", this.marks);
        console.log("College:", this.college);
    }
}

class Result extends Student {

    public showCollege(): void {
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
