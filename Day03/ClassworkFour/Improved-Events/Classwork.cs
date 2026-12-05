using System;
using System.Collections.Generic;
using System.Text;

namespace Improved_Events
{
    class BalanceEventArgs : EventArgs
    {
        public int TxAmount { get; set; }
        public DateTime TxTime { get; set; }

    }

    delegate void BalanceHandler(Account acc, BalanceEventArgs bea);

    class Account
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public double Balance { get; set; }

        private event BalanceHandler _lowBalance = null;

        public event BalanceHandler LowBalance
        {
            add { _lowBalance += value; }
            remove { _lowBalance -= value; }
        }

        public void Deposit(int amount)
        {
            this.Balance += amount;
        }
        public void Withdraw(int amount)
        {
            if (amount > Balance)
            {
                if (_lowBalance != null)
                {
                    BalanceEventArgs bea = new BalanceEventArgs() { TxAmount = amount, TxTime = DateTime.Now };
                    _lowBalance(this, bea);
                }
            }
            else
                this.Balance -= amount;
        }

        public override string ToString()
        {
            return $"Id = {Id} , Type = {Type} , Balance = {Balance}";
        }

    }

    class HDFCbank
    {
        public void SendLowBalance(Account acc, BalanceEventArgs bae)
        {
            string msg = $"Dear Customer, Your account ({acc.Id}),  balance is low ({acc.Balance}). You tried to withdraw {bae.TxAmount} on {bae.TxTime}. Please maintain sufficient balance.";
            Console.WriteLine(msg);
        }

        public void TestTransaction()
        {
            Account acc = new Account() { Id = 101, Type = "Savings", Balance = 5000 };
            // Event users can attach executable code for events by supplying event handlers
            acc.LowBalance += SendLowBalance;
            acc.Deposit(1000);
            Console.WriteLine($" Initial State with 1000 deposit: {acc}");
            acc.Withdraw(4000);
            Console.WriteLine($" Account State after 4000 Withdrawal : {acc}");
            acc.Withdraw(3000);
            Console.WriteLine($" Account State after 3000 Withdrawal : {acc}");
        }
    }

    internal class Classwork
    {
        static void Main(string[] args)
        {
            HDFCbank hdfc = new HDFCbank();
            hdfc.TestTransaction();
        }
    }
}
