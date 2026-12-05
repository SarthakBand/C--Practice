using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
/* 
 BalanceHandler delegate (account, amount)
class Amount 
    -Deposit() and Withdraw()
    -LowBalance event
Banks handling LowBalance with different strategies 
     and TestTransaction() method.
Bank1 
    - Send SMS 
Bank2 
    - Send Email
Bank3 
    - Phone Call
 */

namespace Events
{
    delegate void BalanceHandler(Account acc, double amount);
    class Account
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public double Balance { get; set; }

        //Event 
        public event BalanceHandler LowBalance = null;

        public void Deposit(double amount)
        {
            this.Balance += amount;
        }

        public void Withdraw(double amount)
        {
            if (amount > Balance)
            {
                if (LowBalance != null)
                {
                    LowBalance(this, amount);
                }

            }
            else
                this.Balance -= amount;
        }

        public override string ToString()
        {
            return $"Id: {Id}, Type: {Type}, Balance: {Balance}";
        }
    }

    class HDFCbank
    {
        public static void SendLowBalanceSMS(Account account, double amount)
        {
            string msg = $"SMS : Account {account.Id} has low balance. Current Balance: {account.Balance}, Requested Amount: {amount}";
            Console.WriteLine(msg);
        }

        public void TestTransaction()
        {
            Account acc = new Account() { Id = 101, Type = "Savings", Balance = 1000 };
            acc.LowBalance += SendLowBalanceSMS;

            Console.WriteLine($" Initial State : {acc}");
            acc.Withdraw(500);
            Console.WriteLine($" Withdrawal Result : {acc}");
            acc.Withdraw(1000);
            Console.WriteLine($"Final State : {acc}");
        }
    }

    class SBIbank
    {
        public static void SendLowBalanceEmail(Account acc, double amount)
        {
            string msg = $"Email : Account {acc.Id} has low balance. Current Balance: {acc.Balance}, Requested Amount: {amount}";
            Console.WriteLine(msg);
        }

        public void TestTransaction()
        {
            Account acc = new Account() { Id=1, Balance = 1000, Type = "Credits" };
            acc.LowBalance += SendLowBalanceEmail;
            Console.WriteLine($"Initial State : {acc}");
            acc.Withdraw(500);
            Console.WriteLine($" Withdrawal Result : {acc}");
            acc.Withdraw(1000);
            Console.WriteLine($"Final State : {acc}");
        }
    }

    class Citibank
    {
        public static void SendLowBalanceCall(Account acc, double amount)
        {
            string msg = $"Phone Call : Account {acc.Id} has low balance. Current Balance: {acc.Balance}, Requested Amount: {amount}";
            Console.WriteLine(msg);
        }
        public void TestTransaction()
        {
            Account acc = new Account() { Id = 1, Type = "Current", Balance = 1000 };
            acc.LowBalance += SendLowBalanceCall;
            Console.WriteLine($"Initial State : {acc}");
            acc.Withdraw(500);
            Console.WriteLine($" Withdrawal Result : {acc}");
            acc.Withdraw(1000);
            Console.WriteLine($"Final State : {acc}");
        }
    }
    internal class Classwork
    {
        static void Main(string[] args)
        {
            HDFCbank hdfc = new HDFCbank();
            hdfc.TestTransaction();

            SBIbank sbi = new SBIbank();
            sbi.TestTransaction();

            Citibank citi = new Citibank();
            citi.TestTransaction();
        }
    }
}
