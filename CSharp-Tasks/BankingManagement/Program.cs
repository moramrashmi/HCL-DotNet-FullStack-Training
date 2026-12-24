
using System;
using System.Collections.Generic;

namespace BankingManagement
{
    class Program
    {
        static List<BankAccount> accounts = new List<BankAccount>();

        static void Main(string[] args)
        {
            Console.Clear();
            BankAccount.DisplayBankName();

            int choice;

            do
            {
                BankAccount.DisplayMenu();
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Please enter a valid number!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        CreateAccount();
                        break;

                    case 2:
                        DepositAmount();
                        break;

                    case 3:
                        WithdrawAmount();
                        break;

                    case 4:
                        CheckBalance();
                        break;

                    case 5:
                        DisplayAccountDetails();
                        break;

                    case 6:
                        DisplayTransactionHistory();
                        break;

                    case 7:
                        CalculateInterest();
                        break;

                    case 8:
                        TransferAmount();
                        break;

                    case 9:
                        BankAccount.DisplayBankStatistics();
                        break;

                    case 10:
                        Console.WriteLine("Thank you for using our bank!");
                        break;

                    default:
                        Console.WriteLine("Invalid menu option!");
                        break;
                }

            } while (choice != 10);

            Console.WriteLine("Press any key to close...");
            Console.ReadKey();
        }

        static void CreateAccount()
        {
            BankAccount account = new BankAccount();
            account.CreateAccount();

            if (!account.isActive)
                return;

            foreach (BankAccount existing in accounts)
            {
                if (existing.accountNumber == account.accountNumber)
                {
                    Console.WriteLine("Account number already exists!");
                    BankAccount.totalAccounts--;
                    return;
                }
            }

            accounts.Add(account);
            Console.WriteLine("Account saved successfully!");
        }

        static BankAccount? FindAccount()
        {
            Console.Write("Enter Account Number: ");

            if (!long.TryParse(Console.ReadLine(), out long number))
            {
                Console.WriteLine("Invalid account number!");
                return null;
            }

            foreach (BankAccount account in accounts)
            {
                if (account.accountNumber == number)
                {
                    if (!account.VerifyPin())
                        return null;

                    return account;
                }
            }

            Console.WriteLine("Account not found!");
            return null;
        }

        static void DepositAmount()
        {
            BankAccount? account = FindAccount();

            if (account == null)
                return;

            // Multiple deposits; invalid amounts are skipped.
            for (int i = 1; i <= 3; i++)
            {
                Console.Write($"Enter deposit amount {i}: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal amount) ||
                    amount <= 0)
                {
                    Console.WriteLine("Invalid amount. Skipping this entry.");
                    continue;
                }

                account.Deposit(amount);

                Console.Write("Do you want another deposit? (Y/N): ");
                string answer = Console.ReadLine() ?? "";

                if (answer.Trim().ToUpper() != "Y")
                    break;
            }
        }

        static void WithdrawAmount()
        {
            BankAccount? account = FindAccount();

            if (account == null)
                return;

            Console.Write("Enter withdrawal amount: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                account.Withdraw(amount);
            else
                Console.WriteLine("Invalid amount!");
        }

        static void CheckBalance()
        {
            BankAccount? account = FindAccount();

            if (account != null)
                account.CheckBalance();
        }

        static void DisplayAccountDetails()
        {
            BankAccount? account = FindAccount();

            if (account != null)
                account.DisplayAccountDetails();
        }

        static void DisplayTransactionHistory()
        {
            BankAccount? account = FindAccount();

            if (account != null)
                account.DisplayTransactions();
        }

        static void CalculateInterest()
        {
            BankAccount? account = FindAccount();

            if (account == null)
                return;

            account.CalculateInterest();

            Console.WriteLine("\n----- LOAN CALCULATOR -----");

            Console.Write("Enter loan amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal loanAmount) ||
                loanAmount <= 0)
            {
                Console.WriteLine("Invalid loan amount!");
                return;
            }

            Console.Write("Enter annual interest rate (e.g. 0.10 for 10%): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal rate) ||
                rate < 0)
            {
                Console.WriteLine("Invalid interest rate!");
                return;
            }

            Console.Write("Enter loan period in years: ");
            if (!int.TryParse(Console.ReadLine(), out int years) || years <= 0)
            {
                Console.WriteLine("Invalid loan period!");
                return;
            }

            BankAccount.CalculateLoanDetails(
                loanAmount,
                rate,
                years,
                out decimal interest,
                out decimal repayment,
                out decimal monthlyInstallment
            );

            Console.WriteLine($"Loan Interest: Rs.{interest:F2}");
            Console.WriteLine($"Total Repayment: Rs.{repayment:F2}");
            Console.WriteLine($"Monthly Installment: Rs.{monthlyInstallment:F2}");
        }

        static void TransferAmount()
        {
            Console.WriteLine("Enter sender account details:");
            BankAccount? sender = FindAccount();

            if (sender == null)
                return;

            Console.WriteLine("Enter receiver account number:");

            if (!long.TryParse(Console.ReadLine(), out long receiverNumber))
            {
                Console.WriteLine("Invalid receiver account number!");
                return;
            }

            BankAccount? receiver = null;

            foreach (BankAccount account in accounts)
            {
                if (account.accountNumber == receiverNumber)
                {
                    receiver = account;
                    break;
                }
            }

            if (receiver == null)
            {
                Console.WriteLine("Receiver account not found!");
                return;
            }

            if (sender.accountNumber == receiver.accountNumber)
            {
                Console.WriteLine("Cannot transfer to the same account!");
                return;
            }

            Console.Write("Enter transfer amount: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.WriteLine("Invalid amount!");
                return;
            }

            sender.TransferAmount(receiver, amount);
        }
    }
}
