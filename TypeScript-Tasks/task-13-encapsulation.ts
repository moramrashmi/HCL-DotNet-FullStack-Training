
export {};

class BankAccount {

    private balance: number = 1000;

    public deposit(amount: number): void {
        if (amount > 0) {
            this.balance += amount;
            console.log("Amount deposited:", amount);
        }
    }

    public withdraw(amount: number): void {
        if (amount > 0 && amount <= this.balance) {
            this.balance -= amount;
            console.log("Amount withdrawn:", amount);
        } else {
            console.log("Insufficient balance!");
        }
    }

    public getBalance(): number {
        return this.balance;
    }
}

const account = new BankAccount();

console.log("Initial Balance:", account.getBalance());

account.deposit(500);
account.withdraw(200);

console.log("Final Balance:", account.getBalance());
