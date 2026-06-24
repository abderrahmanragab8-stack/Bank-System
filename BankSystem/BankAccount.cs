using System;
using System.Collections.Generic;

namespace BankSystem
{
    public abstract class BankAccount<T>
    {
        protected T acc_no;
        protected string owner_name;
        protected double balance;
        protected DateTime date_created;
        protected List<Transaction<T>> transactionHistory;

        public BankAccount()
        {
            acc_no = default(T);
            owner_name = null;
            balance = 0;
            date_created = DateTime.Now;
            transactionHistory = new List<Transaction<T>>();
        }

        public BankAccount(T id, string name, double first_deposit)
        {
            Acc_no = id;
            Owner_name = name;
            Balance = first_deposit;
            date_created = DateTime.Now;
            transactionHistory = new List<Transaction<T>>();
        }

        public T Acc_no
        {
            get { return acc_no; }
            set
            {
                if (value != null && !value.Equals(default(T))) { acc_no = value; }
                else { Console.WriteLine("Invalid account number"); }
            }
        }

        public string Owner_name
        {
            get { return owner_name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                { Console.WriteLine("Name cannot be empty"); }
                else
                { owner_name = value; }
            }
        }

        public double Balance
        {
            get { return balance; }
            set
            {
                if (value >= 0) { balance = value; }
                else { Console.WriteLine("Balance cannot be negative"); }
            }
        }

        public DateTime Date_created
        {
            get { return date_created; }
        }

        public List<Transaction<T>> TransactionHistory
        {
            get { return transactionHistory; }
        }

        public virtual void deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid amount");
                return;
            }

            Balance = Balance + amount;

            Transaction<T> t = new Transaction<T>(
                transactionHistory.Count + 1,
                TransactionType.Deposit,
                amount,
                this
            );
            transactionHistory.Add(t);

            Console.WriteLine("added: " + amount);
        }

        public virtual void withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid amount");
                return;
            }
            else if (amount > Balance)
            {
                Console.WriteLine("Not enough money");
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

                Console.WriteLine("withdrew: " + amount);
            }
        }

        public double get_balance()
        {
            return Balance;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine("Account no: " + Acc_no);
            Console.WriteLine("Owner : " + Owner_name);
            Console.WriteLine("Balance : " + Balance.ToString("F2"));
            Console.WriteLine("Date created : " + Date_created.ToString("dd/MM/yyyy"));
        }

        public void DisplayTransactionHistory()
        {
            Console.WriteLine("Transaction history for account: " + Acc_no);
            if (transactionHistory.Count == 0)
            {
                Console.WriteLine("No transactions yet");
                return;
            }
            for (int i = 0; i < transactionHistory.Count; i++)
            {
                transactionHistory[i].DisplayInfo();
            }
        }

        public abstract void DisplayCompanyPolicy();

        
        public abstract void ApplyAccountPolicy();
    }
}
