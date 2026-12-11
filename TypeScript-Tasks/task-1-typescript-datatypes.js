export {};
// 1. Number
let studentAge = 21;
let marks = 85.5;
// 2. String
let studentName = "Rashmi";
// 3. Boolean
let isPassed = true;
// 4. Array
let subjects = ["Java", "TypeScript", "SQL"];
// 5. Object
let student = {
    name: "Rashmi",
    age: 21
};
let emp = {
    id: 101,
    name: "Rashmi"
};
// 7. Class Type
class College {
    collegeName = "SRGEC";
}
let college = new College();
// 8. Null
let emptyValue = null;
// 9. Undefined
let undefinedValue = undefined;
// 10. Unknown
let data = "Hello TypeScript";
// 11. Union (|)
let userId = 101;
userId = "EMP101";
let s1 = {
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
//# sourceMappingURL=task-1-typescript-datatypes.js.map