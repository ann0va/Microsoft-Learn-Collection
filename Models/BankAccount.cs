using System;
using System.Collections.Generic;
using System.ComponentModel;

// TASK 4: Step 1 - Add System.Collections.Generic namespace

namespace Data_M2;

public class BankAccount : IBankAccount
{
    private static int s_nextAccountNumber;

    // Public read-only static properties
    public static double TransactionRate { get; private set; }
    public static double MaxTransactionFee { get; private set; }
    public static double OverdraftRate { get; private set; }
    public static double MaxOverdraftFee { get; private set; }

    public int AccountNumber { get; }
    public string CustomerId { get; }
    public double Balance { get; internal set; } = 0;
    public string AccountType { get; set; } = "Checking";
    public virtual double InterestRate { get; protected set; } // Virtual property to allow overriding in derived classes

    static BankAccount()
    {
        Random random = new Random();
        s_nextAccountNumber = random.Next(10000000, 20000000);
        TransactionRate = 0.01; // Default transaction rate for wire transfers and cashier's checks
        MaxTransactionFee = 10; // Maximum transaction fee for wire transfers and cashier's checks
        OverdraftRate = 0.05; // Default penalty rate for an overdrawn checking account (negative balance)
        MaxOverdraftFee = 10; // Maximum overdraft fee for an overdrawn checking account
    }

    public BankAccount(string customerIdNumber, double balance = 200, string accountType = "Checking")
    {
        this.AccountNumber = s_nextAccountNumber++;
        this.CustomerId = customerIdNumber;
        this.Balance = balance;
        this.AccountType = accountType;
    }

    // Copy constructor for BankAccount
    public BankAccount(BankAccount existingAccount)
    {
        this.AccountNumber = s_nextAccountNumber++;
        this.CustomerId = existingAccount.CustomerId;
        this.Balance = existingAccount.Balance;
        this.AccountType = existingAccount.AccountType;
    }

    // TASK 4: Update BankAccount Class
    // Purpose: Add Owner and Transactions properties for customer reference and transaction tracking.

    // TASK 4: Step 2 - Add Owner property to reference BankCustomer
    public BankCustomer Owner { get; set; }


    // TASK 4: Step 3 - Add List<Transaction> property to track transactions
    public List<Transaction> Transactions { get; set; } = new List<Transaction>();

    private AddTransaction(string type,double amount, string description, DateTime date, string transactionType,
        string accountNumber, string customerId)
    {
        var  transaction = new Transaction(type, amount, description, date, transactionType, accountNumber, customerId);
        Transactions.Add(transaction);
    }

    // TASK 4: Step 4 - Add methods to log transactions (e.g., AddTransaction)
    // Placeholder for adding methods to log transactions
    
    // Method to deposit money into the account
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            // TASK 4: Step 4a - Add logic to log the deposit transaction
            AddTransaction("Deposit", amount, "Deposit", DateTime.Now, "Deposit", AccountNumber.ToString(), CustomerId);
        }
    }

    // Method to withdraw money from the account
    public virtual bool Withdraw(double amount)
    {
        if (amount > 0 && Balance >= amount)
        {
            Balance -= amount;
            // TASK 4: Step 4b - Add logic to log the withdrawal transaction
            AddTransaction("Withdrawal", amount, "Withdrawal", DateTime.Now, "Withdrawal", AccountNumber.ToString(), CustomerId);
            return true;
        }
        return false;
    }

    // Method to transfer money to another account
    public bool Transfer(IBankAccount targetAccount, double amount)
    {
        if (Withdraw(amount))
        {
            targetAccount.Deposit(amount);
            // TASK 4: Step 4c - Add logic to log the transfer transaction
            AddTransaction("Transfer", amount, "Transfer", DateTime.Now, "Transfer", AccountNumber.ToString(), CustomerId);

            return true;
        }
        return false;
    }

    // Method to apply interest
    public void ApplyInterest(double years)
    {
        double interest = AccountCalculations.CalculateCompoundInterest(Balance, InterestRate, years);
        Balance += interest;
        // TASK 4: Step 4d - Add logic to log the interest transaction
       AddTransaction("Interest", interest, "Interest", DateTime.Now, "Interest", AccountNumber.ToString(), CustomerId);
       

    }

    // Method to apply refund
    public void ApplyRefund(double refund)
    {
        Balance += refund;
        // TASK 4: Step 4e - Add logic to log the refund transaction
        AddTransaction("Refund", refund, "Refund", DateTime.Now, "Refund", AccountNumber.ToString(), CustomerId);
        

    }

    // Method to issue a cashier's check
    public bool IssueCashiersCheck(double amount)
    {
        if (amount > 0 && Balance >= amount + BankAccount.MaxTransactionFee)
        {
            Balance -= amount;
            double fee = AccountCalculations.CalculateTransactionFee(amount, BankAccount.TransactionRate, BankAccount.MaxTransactionFee);
            Balance -= fee;
            // TASK 4: Step 4f - Add logic to log the cashier's check transaction
            AddTransaction("Cashiers Check", amount, "Cashiers Check", DateTime.Now, "Cashier's check issued from account", AccountNumber.ToString(), CustomerId);
            AddTransaction("Transaction Fee", fee, "Transaction Fee", DateTime.Now, "Cashier's check issued from account\n", AccountNumber.ToString(), CustomerId);
            
            return true;
        }
        return false;
    }

    // Method to display account information
    public virtual string DisplayAccountInfo()
    {
        return $"Account Number: {AccountNumber}, Type: {AccountType}, Balance: {Balance:C}, Interest Rate: {InterestRate:P}, Customer ID: {CustomerId}";
    }
}