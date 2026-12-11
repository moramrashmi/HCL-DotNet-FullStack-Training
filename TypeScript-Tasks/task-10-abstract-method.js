export {};
class Animal {
}
class Dog extends Animal {
    makeSound() {
        console.log("Dog says: Bow Bow!");
    }
}
class Cat extends Animal {
    makeSound() {
        console.log("Cat says: Meow Meow!");
    }
}
const dog = new Dog();
const cat = new Cat();
dog.makeSound();
cat.makeSound();
//# sourceMappingURL=task-10-abstract-method.js.map