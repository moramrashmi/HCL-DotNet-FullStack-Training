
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
let animal1: Animal = new Dog();
let animal2: Animal = new Cat();

animal1.sound();
animal2.sound();
