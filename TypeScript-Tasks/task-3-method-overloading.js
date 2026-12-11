class Calculator {
    add(a, b, c) {
        if (c !== undefined) {
            return a + b + c;
        }
        return a + b;
    }
}
let calc = new Calculator();
console.log("Addition of 2 numbers:", calc.add(10, 20));
console.log("Addition of 3 numbers:", calc.add(10, 20, 30));
export {};
//# sourceMappingURL=task-3-method-overloading.js.map