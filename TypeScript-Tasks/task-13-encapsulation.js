export {};
class BankAccount {
    balance = 1000;
    deposit(amount) {
        if (amount > 0) {
            this.balance += amount;
            console.log("Amount deposited:", amount);
        }
    }
    withdraw(amount) {
        if (amount > 0 && amount <= this.balance) {
            this.balance -= amount;
            console.log("Amount withdrawn:", amount);
        }
        else {
            console.log("Insufficient balance!");
        }
    }
    getBalance() {
        return this.balance;
    }
}
const account = new BankAccount();
console.log("Initial Balance:", account.getBalance());
account.deposit(500);
account.withdraw(200);
console.log("Final Balance:", account.getBalance());
//# sourceMappingURL=task-13-encapsulation.js.map