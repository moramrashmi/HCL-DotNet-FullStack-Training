export {};
class Vehicle {
    brand;
    constructor(brand) {
        this.brand = brand;
    }
    displayBrand() {
        console.log("Brand:", this.brand);
    }
}
class Car extends Vehicle {
    start() {
        console.log("Car starts with a key.");
    }
}
class Bike extends Vehicle {
    start() {
        console.log("Bike starts with a button.");
    }
}
const car = new Car("Toyota");
const bike = new Bike("Honda");
car.displayBrand();
car.start();
bike.displayBrand();
bike.start();
//# sourceMappingURL=task-11-abstract-class.js.map