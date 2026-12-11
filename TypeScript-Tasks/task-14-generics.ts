
export {};

// Generic Function
function display<T>(value: T): T {
    return value;
}

console.log("Number:", display<number>(100));

console.log("String:", display<string>("Hello Rashmi"));

console.log("Boolean:", display<boolean>(true));


// Generic Class
class Box<T> {

    constructor(public value: T) {}

    getValue(): T {
        return this.value;
    }
}

const numberBox = new Box<number>(500);
const stringBox = new Box<string>("TypeScript");

console.log("Number Box:", numberBox.getValue());
console.log("String Box:", stringBox.getValue());
