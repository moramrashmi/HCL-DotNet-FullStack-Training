
export {};

abstract class Animal {

    abstract makeSound(): void;

}

class Dog extends Animal {

    makeSound(): void {
        console.log("Dog says: Bow Bow!");
    }

}

class Cat extends Animal {

    makeSound(): void {
        console.log("Cat says: Meow Meow!");
    }

}

const dog = new Dog();
const cat = new Cat();

dog.makeSound();
cat.makeSound();
