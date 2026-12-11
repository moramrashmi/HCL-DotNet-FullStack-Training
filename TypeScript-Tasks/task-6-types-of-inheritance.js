export {};
// Single Inheritance
class Animal {
    eat() {
        console.log("Animal eats food");
    }
}
class Dog extends Animal {
    bark() {
        console.log("Dog barks");
    }
}
// Multilevel Inheritance
class Puppy extends Dog {
    play() {
        console.log("Puppy plays");
    }
}
// Hierarchical Inheritance
class Cat extends Animal {
    meow() {
        console.log("Cat meows");
    }
}
// Objects
let dog = new Dog();
dog.eat();
dog.bark();
let puppy = new Puppy();
puppy.eat();
puppy.bark();
puppy.play();
let cat = new Cat();
cat.eat();
cat.meow();
//# sourceMappingURL=task-6-types-of-inheritance.js.map