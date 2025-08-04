using System;

namespace Data_M2;

// TASK 5: Create Transaction Class
// Purpose: Represent deposits, withdrawals, and transfers.

public class Transaction
{
    private static int _nextTransactionId = 1;
    // TASK 5: Step 1 - Add properties for transaction details
    public int TransactionId { get; }
    public string Type { get; set; }
    public double Amount { get; set; }
    public DateTime Date { get; set; }
    public int SourceAccountNumber { get; set; }
    public int? TargetAccountNumber { get; set; }
    


    // TASK 5: Step 2 - Add a constructor to initialize transaction details
    public Transaction(int transactionId,string type, double amount, DateTime date,int sourceAccountNumber,
        int? targetAccountNumber = null)
    {
        TransactionId = _nextTransactionId++;
        Type = type;
        Amount = amount;
        Date = DateTime.Now;
        SourceAccountNumber = sourceAccountNumber;
        TargetAccountNumber = targetAccountNumber;
    }
    
    // Generate Hash 

    public override bool Equals(object obj)
    {
        if (obj is Transaction transaction)
        {
            return transaction.TransactionId == TransactionId;
        }
        
        return false;
    }
    public override int GetHashCode()
    {
        return base.GetHashCode();
    }
}
