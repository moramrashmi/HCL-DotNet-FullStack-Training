import { callUsers } from "./model/Users.js";
import { Product } from "./model/Products.js";
import { Order } from "./model/Orders.js";

// User Details
let user = callUsers({
    name: "sai",
    phoneNo: 9874561230,
    age: 25,
    email: "sai@gmail.com"
});

console.log(user);

// Product Details
class Display extends Product {

    static callProductProperties() {

        let p1 = new Display({
            name: "laptop",
            brand: "Hp",
            price: 5200
        });

        console.log(p1.getProducts());

        p1.productDetails.name = "Mobile";
        p1.productDetails.brand = "One Plus";

        console.log("Updated Product Name :", p1.getProducts());
    }
}

Display.callProductProperties();

// Order Details
class DisplayOrder extends Order {

    static callOrderProperties() {

        let o1 = new DisplayOrder({
            orderId: 101,
            productName: "Mobile",
            quantity: 2,
            price: 5200,
            status: "Pending"
        });

        console.log(o1.getOrders());

        o1.orderDetails.status = "Delivered";

        console.log("Updated Order Details :", o1.getOrders());
    }
}

DisplayOrder.callOrderProperties();