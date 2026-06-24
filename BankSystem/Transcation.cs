using System;

namespace BankSystem
{
    public enum TransactionType
    {
        Deposit,
        Withdrawal,
    }

    public class Transaction<T>
    {
        protected int transactionID;
        protected TransactionType transactionType;
        protected double amount;
        protected DateTime transactionDate;
        protected BankAccount<T> associatedAccountNumber;

        public Transaction()
        {
            transactionID = 0;
            amount = 0;
            transactionDate = DateTime.Now;
            associatedAccountNumber = null;
        }

        public Transaction(int transactionID, TransactionType transactionType, double amount, BankAccount<T> associatedAccountNumber)
        {
            TransactionID = transactionID;
            Type = transactionType;          
            Amount = amount;
            transactionDate = DateTime.Now;
            AssociatedAccountNumber = associatedAccountNumber;
        }

        public int TransactionID
        {
            get { return transactionID; }
            set
            {
                if (value >= 0)
                { transactionID = value; }
                else
                { Console.WriteLine("Invalid transaction ID"); }
            }
        }

      
        public TransactionType Type
        {
            get { return transactionType; }
            set { transactionType = value; }
        }

        public double Amount
        {
            get { return amount; }
            set
            {
                if (value >= 0)
                    amount = value;
                else
                    Console.WriteLine("Invalid amount");
            }
        }

        public DateTime TransactionDate
        {
            get { return transactionDate; }
            set { transactionDate = value; }
        }

        public BankAccount<T> AssociatedAccountNumber
        {
            get { return associatedAccountNumber; }
            set
            {
                if (value != null)
                { associatedAccountNumber = value; }
                else
                { Console.WriteLine("Invalid account number"); }
            }
        }

        public void DisplayInfo()
        {
      
            Console.WriteLine($"ID: {TransactionID} | Type: {Type} | Amount: {Amount} | Date: {TransactionDate.ToString("dd/MM/yyyy HH:mm")}");
        }
    }
}