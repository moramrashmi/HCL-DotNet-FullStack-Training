export {};
class Animal {
    sound() {
        console.log("Animal makes a sound");
    }
}
class Dog extends Animal {
    sound() {
        console.log("Dog barks");
    }
}
class Cat extends Animal {
    sound() {
        console.log("Cat meows");
    }
}
let dog = new Dog();
let cat = new Cat();
dog.sound();
cat.sound();
//# sourceMappingURL=task-4-method-overriding.js.map