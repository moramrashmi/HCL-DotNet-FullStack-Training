class Parent {
    static display() {
        console.log("Parent class method");
    }
}
class Child extends Parent {
    static display() {
        console.log("Child class method");
    }
}
// Calling methods using class names
Parent.display();
Child.display();
export {};
//# sourceMappingURL=task-5-method-hiding.js.map