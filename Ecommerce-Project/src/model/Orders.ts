import type { OrdersType } from '../types/OrdersTypes.js';

export class Order {

    protected orderDetails: OrdersType;

    protected constructor(orderDetails: OrdersType) {
        this.orderDetails = orderDetails;
    }

    getOrders(): OrdersType {
        return this.orderDetails;
    }
}