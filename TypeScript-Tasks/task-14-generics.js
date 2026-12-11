export {};
// Generic Function
function display(value) {
    return value;
}
console.log("Number:", display(100));
console.log("String:", display("Hello Rashmi"));
console.log("Boolean:", display(true));
// Generic Class
class Box {
    value;
    constructor(value) {
        this.value = value;
    }
    getValue() {
        return this.value;
    }
}
const numberBox = new Box(500);
const stringBox = new Box("TypeScript");
console.log("Number Box:", numberBox.getValue());
console.log("String Box:", stringBox.getValue());
//# sourceMappingURL=task-14-generics.js.map