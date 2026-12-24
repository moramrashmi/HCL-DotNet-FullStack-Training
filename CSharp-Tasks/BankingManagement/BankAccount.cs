
using System;
using System.Collections.Generic;

namespace BankingManagement
{
    public class BankAccount
    {
        public long accountNumber;
        public string accountHolderName = "";
        public decimal balance;
        public string accountType = "";
        public int age;
        public char gender;
        public bool isActive;

        // Demo PIN only; do not use real banking credentials.
        public string pin = "";

        public static string bankName = "Rashmi National Bank";
        public static int totalAccounts = 0;
        public static int totalTransactions = 0;

        public const decimal MINIMUM_BALANCE = 500m;
        public const decimal MAXIMUM_WITHDRAWAL = 25000m;

        public readonly DateTime accountCreatedDate;
        public List<Transaction> transactions = new();

        public BankAccount()
        {
            accountCreatedDate = DateTime.Now;
        }

        public void CreateAccount()
        {
            Console.Write("Enter Account Number: ");
            if (!long.TryParse(Console.ReadLine(), out accountNumber) ||
                !ValidateAccountNumber(accountNumber))
            {
                Console.WriteLine("Invalid account number!");
                return;
            }

            Console.Write("Enter Account Holder Name: ");
            accountHolderName = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(accountHolderName))
            {
                Console.WriteLine("Name cannot be empty!");
                return;
            }

            Console.Write("Enter Age: ");
            if (!int.TryParse(Console.ReadLine(), out age) || age <= 0)
            {
                Console.WriteLine("Invalid age!");
                return;
            }

            Console.Write("Enter Gender (M/F): ");
            int genderValue = Console.Read();
            Console.ReadLine();
            gender = char.ToUpper((char)genderValue);

            Console.Write("Enter Account Type (Savings/Current/Salary): ");
            accountType = Console.ReadLine() ?? "";

            Console.Write("Create a 4-digit demo PIN: ");
            pin = Console.ReadLine() ?? "";

            if (pin.Length != 4 || !int.TryParse(pin, out _))
            {
                Console.WriteLine("PIN must contain exactly 4 digits!");
                return;
            }

            Console.Write("Enter Initial Deposit: ");
            if (!decimal.TryParse(Console.ReadLine(), out balance) ||
                balance < MINIMUM_BALANCE)
            {
                Console.WriteLine("Minimum initial balance is Rs.500!");
                return;
            }

            isActive = true;
            totalAccounts++;

            Console.WriteLine("Account created successfully!");
            Console.WriteLine($"Account Number: {accountNumber}");
            Console.WriteLine($"Holder: {accountHolderName}");
            Console.WriteLine($"Balance: Rs.{balance}");
        }

        public bool VerifyPin()
        {
            int attempts = 0;

            while (attempts < 3)
            {
                Console.Write("Enter your 4-digit PIN: ");
                string enteredPin = Console.ReadLine() ?? "";

                if (enteredPin == pin)
                {
                    Console.WriteLine("PIN verified successfully!");
                    break;
                }

                attempts++;
                Console.WriteLine($"Incorrect PIN! Attempts left: {3 - attempts}");
            }

            if (attempts == 3)
            {
                Console.WriteLine("Account temporarily locked due to wrong PIN.");
                return false;
            }

            return true;
        }

        public void Deposit(decimal amount)
        {
            if (!isActive)
                Console.WriteLine("Account is inactive!");
            else if (amount <= 0)
                Console.WriteLine("Deposit amount must be positive!");
            else
            {
                UpdateBalance(ref balance, amount);
                AddTransaction("Deposit", amount);
                Console.WriteLine($"Deposit successful. Balance: Rs.{balance}");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (!isActive)
                Console.WriteLine("Account is inactive!");
            else if (amount <= 0)
                Console.WriteLine("Amount must be positive!");
            else if (amount > MAXIMUM_WITHDRAWAL)
                Console.WriteLine("Maximum withdrawal is Rs.25000!");
            else if (balance - amount < MINIMUM_BALANCE)
                Console.WriteLine("Minimum balance of Rs.500 must be maintained!");
            else
            {
                balance -= amount;
                AddTransaction("Withdrawal", amount);
                Console.WriteLine($"Withdrawal successful. Balance: Rs.{balance}");
            }
        }

        public void TransferAmount(BankAccount receiver, decimal amount)
        {
            if (!isActive || !receiver.isActive)
            {
                Console.WriteLine("Both accounts must be active!");
                return;
            }

            if (amount <= 0 || balance - amount < MINIMUM_BALANCE)
            {
                Console.WriteLine("Invalid amount or insufficient balance!");
                return;
            }

            balance -= amount;
            receiver.balance += amount;

            AddTransaction("Transfer Sent", amount);
            receiver.AddTransaction("Transfer Received", amount);

            Console.WriteLine("Transfer successful!");
            Console.WriteLine($"Your balance: Rs.{balance}");
        }

        private void AddTransaction(string type, decimal amount)
        {
            totalTransactions++;
            transactions.Add(new Transaction(
                totalTransactions, type, amount, balance));
        }

        public void CheckBalance()
        {
            Console.WriteLine($"Holder: {accountHolderName}");
            Console.WriteLine($"Account: {accountNumber}");
            Console.WriteLine($"Balance: Rs.{balance}");
        }

        public void DisplayAccountDetails()
        {
            Console.WriteLine("\n----- ACCOUNT DETAILS -----");
            Console.WriteLine($"Account Number: {accountNumber}");
            Console.WriteLine($"Name: {accountHolderName}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Gender: {gender}");
            Console.WriteLine($"Account Type: {accountType}");
            Console.WriteLine($"Balance: Rs.{balance}");
            Console.WriteLine($"Active: {isActive}");
            Console.WriteLine($"Created: {accountCreatedDate}");
            Console.WriteLine($"Description: {GetAccountTypeDescription()}");
            Console.WriteLine($"Category: {GetCustomerCategory()}");
        }

        public void DisplayTransactions()
        {
            Console.WriteLine("\n----- TRANSACTION HISTORY -----");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions found.");
                return;
            }

            foreach (Transaction transaction in transactions)
                transaction.DisplayTransaction();
        }

        public string GetAccountTypeDescription()
        {
            switch (accountType.Trim().ToLower())
            {
                case "savings":
                    return "Personal Savings Account";
                case "current":
                    return "Business Current Account";
                case "salary":
                    return "Salary Account";
                default:
                    return "Other Account";
            }
        }

        public string GetCustomerCategory()
        {
            if (age < 18)
                return "Minor";
            else if (age <= 60)
                return "Adult";
            else
                return "Senior Citizen";
        }

        public void CalculateInterest()
        {
            decimal rate = accountType.Trim().ToLower() switch
            {
                "savings" => 0.04m,
                "current" => 0.00m,
                "salary" => 0.035m,
                _ => 0.00m
            };

            decimal interest = CalculateAnnualInterest(balance, rate);

            Console.WriteLine($"Annual Rate: {rate * 100}%");
            Console.WriteLine($"Annual Interest: Rs.{interest}");

            decimal projectedBalance = balance;

            for (int year = 1; year <= 5; year++)
            {
                projectedBalance += CalculateAnnualInterest(projectedBalance, rate);
                Console.WriteLine($"Year {year}: Rs.{projectedBalance:F2}");
            }
        }

        // Pass by value
        public static decimal CalculateAnnualInterest(decimal amount, decimal rate)
        {
            decimal interest = amount * rate;
            Console.WriteLine($"Original balance remains unchanged: Rs.{amount}");
            return interest;
        }

        // Pass by reference
        public static void UpdateBalance(ref decimal amount, decimal deposit)
        {
            amount += deposit;
        }

        // Out parameters
        public static void CalculateLoanDetails(
            decimal loanAmount, decimal annualRate, int years,
            out decimal interest, out decimal repayment,
            out decimal monthlyInstallment)
        {
            interest = loanAmount * annualRate * years;
            repayment = loanAmount + interest;
            monthlyInstallment = repayment / (years * 12);
        }

        public static bool ValidateAccountNumber(long number)
        {
            return number > 0;
        }

        public static void DisplayBankName()
        {
            Console.WriteLine($"Welcome to {bankName}");
        }

        public static void DisplayBankStatistics()
        {
            Console.WriteLine($"Bank: {bankName}");
            Console.WriteLine($"Total Accounts: {totalAccounts}");
            Console.WriteLine($"Total Transactions: {totalTransactions}");
        }

        public static void DisplayMenu()
        {
            Console.WriteLine("\n========== BANK MENU ==========");
            Console.WriteLine("1. Create Bank Account");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Check Balance");
            Console.WriteLine("5. Display Account Details");
            Console.WriteLine("6. Display Transaction History");
            Console.WriteLine("7. Calculate Interest");
            Console.WriteLine("8. Transfer Amount");
            Console.WriteLine("9. Display Bank Statistics");
            Console.WriteLine("10. Exit");
            Console.WriteLine("===============================");
        }
    }
}
