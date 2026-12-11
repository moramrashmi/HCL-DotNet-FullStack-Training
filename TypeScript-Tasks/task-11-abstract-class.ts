
export {};

abstract class Vehicle {

    constructor(public brand: string) {}

    displayBrand(): void {
        console.log("Brand:", this.brand);
    }

    abstract start(): void;
}

class Car extends Vehicle {

    start(): void {
        console.log("Car starts with a key.");
    }
}

class Bike extends Vehicle {

    start(): void {
        console.log("Bike starts with a button.");
    }
}

const car = new Car("Toyota");
const bike = new Bike("Honda");

car.displayBrand();
car.start();

bike.displayBrand();
bike.start();
