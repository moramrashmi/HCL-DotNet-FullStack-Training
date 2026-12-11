class Animal {
    sound() {
        console.log("Animal makes sound");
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
// Parent reference
let animal1 = new Dog();
let animal2 = new Cat();
animal1.sound();
animal2.sound();
export {};
//# sourceMappingURL=task-8-polymorphism.js.map