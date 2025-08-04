using System;
// TASK 6: Step 1 - Add using directive for collections - System.Collections.Generic

namespace Data_M2;

// TASK 6: Create SimulateDepositWithdrawTransfer Class
// Purpose: Simulate and log transactions.

public class SimulateDepositWithdrawTransfer
{
    // TASK 6: Step 2 - Add methods to simulate deposits

    public void SimulateDeposit(IBankAccount account , double amount)
    {
        if (account != null && amount > 0)
        {
            Console.WriteLine($"Simulation deposit of {amount:C} to account {account.AccountNumber}");
            account.Deposit(amount);
            Console.WriteLine($"New balance:{account.Balance:C}");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
        
    }
    // TASK 6: Step 3 - Add methods to simulate withdrawals
    public void SimulateWithdraw(IBankAccount account, double amount)
    {

        if (account == null || amount <= 0)
        {
            Console.WriteLine($"Simulation withdrawal of {amount:C} from account {account.AccountNumber}");
            bool success = account.Withdraw(amount);
            if (success)
            {
                Console.WriteLine($"New balance:{account.Balance:C}");
            }
            else
            {
                Console.WriteLine("Insufficient funds.");
            }
        }
        else
        {
            Console.WriteLine("Invalid withdrawal amount.");
        }
        
        
    }

    // TASK 6: Step 4 - Add methods to simulate transfers
    public void SimulateTransfer(IBankAccount sourceAccount, IBankAccount targetAccount, double amount)
    {
        if( sourceAccount != null && targetAccount != null && amount > 0)
        {
            Console.WriteLine($"Simulation transfer of {amount:C} from account {sourceAccount.AccountNumber} to account {targetAccount.AccountNumber}");
            bool success = sourceAccount.Transfer(targetAccount, amount);
            if (success)
            {
                Console.WriteLine($"Transfer successful.");
                Console.WriteLine($"Source account new balance:{sourceAccount.Balance:C}");
                Console.WriteLine($"Target account new balance:{targetAccount.Balance:C}");
            }
            else
            {
                Console.WriteLine("Transfer failed. Insufficient funds.");
            }
        }
    }
}
