using System;

namespace BankSystem
{
    public class CurrentAccount<T> : BankAccount<T>
    {
        protected double overdraftLimit;

        public CurrentAccount()
        {
            OverdraftLimit = 0;
        }

        public CurrentAccount(string name, T accNum, double initialBalance, double overdraft)
            : base(accNum, name, initialBalance)
        {
            OverdraftLimit = overdraft;
        }

        public double OverdraftLimit
        {
            get { return overdraftLimit; }
            set
            {
                if (value >= 0)
                { overdraftLimit = value; }
                else
                { Console.WriteLine("Overdraft limit cannot be negative"); }
            }
        }

        public override void withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid amount");
                return;
            }
            else if ((Balance - amount) < -overdraftLimit)
            {
                Console.WriteLine("Exceeded overdraft limit");
                return;
            }
            else
            {
                Balance = Balance - amount;

                Transaction<T> t = new Transaction<T>(
                    transactionHistory.Count + 1,
                    TransactionType.Withdrawal,
                    amount,
                    this
                );
                transactionHistory.Add(t);

                Console.WriteLine("Withdraw successful new balance: " + Balance);
            }
        }

       
        public override void ApplyAccountPolicy()
        {
            if (Balance >= 0)
                Console.WriteLine("Account is in good standing");
            else
                Console.WriteLine("Your account is overdrawn");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Overdraft Limit: " + overdraftLimit);
        }

        public override void DisplayCompanyPolicy()
        {
            Console.WriteLine("Current account policy: \n1. No interest is earned on current accounts.\n2. Overdraft facility is available up to a certain limit.\n3. Withdrawals can be made without any restrictions as long as the overdraft limit is not exceeded.");
        }
    }
}
