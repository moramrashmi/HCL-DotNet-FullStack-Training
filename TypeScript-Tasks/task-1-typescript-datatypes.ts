export {};
// 1. Number
let studentAge: number = 21;
let marks: number = 85.5;

// 2. String
let studentName: string = "Rashmi";

// 3. Boolean
let isPassed: boolean = true;

// 4. Array
let subjects: string[] = ["Java", "TypeScript", "SQL"];

// 5. Object
let student: object = {
    name: "Rashmi",
    age: 21
};

// 6. Interface Type
interface Employee {
    id: number;
    name: string;
}

let emp: Employee = {
    id: 101,
    name: "Rashmi"
};

// 7. Class Type
class College {
    collegeName: string = "SRGEC";
}

let college: College = new College();

// 8. Null
let emptyValue: null = null;

// 9. Undefined
let undefinedValue: undefined = undefined;

// 10. Unknown
let data: unknown = "Hello TypeScript";

// 11. Union (|)
let userId: number | string = 101;
userId = "EMP101";

// 12. Intersection (&)
type Person = {
    name: string;
};

type StudentDetails = {
    rollNo: number;
};

type CompleteStudent = Person & StudentDetails;

let s1: CompleteStudent = {
    name: "Rashmi",
    rollNo: 101
};

// Display output
console.log("Age:", studentAge);
console.log("Marks:", marks);
console.log("Name:", studentName);
console.log("Passed:", isPassed);
console.log("Subjects:", subjects);
console.log("Employee:", emp);
console.log("College:", college.collegeName);
console.log("Null:", emptyValue);
console.log("Undefined:", undefinedValue);
console.log("Unknown:", data);
console.log("User ID:", userId);
console.log("Complete Student:", s1);
