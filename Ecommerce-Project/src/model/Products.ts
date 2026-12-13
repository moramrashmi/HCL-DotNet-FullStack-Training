import type { ProductType } from '../types/ProductType.ts';

export class Product {

    protected productDetails: ProductType;

    protected constructor(productDetails: ProductType) {
        this.productDetails = productDetails;
    }

    getProducts(): ProductType {
        return this.productDetails;
    }
}