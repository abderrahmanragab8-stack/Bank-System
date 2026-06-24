using System;
using System.Collections.Generic;

namespace BankSystem
{
    internal class AccountManager<T>
    {
        private List<BankAccount<T>> accounts;
        private List<Transaction<T>> transactions;

        public AccountManager()
        {
            accounts = new List<BankAccount<T>>();
            transactions = new List<Transaction<T>>();
        }

        public void CreateAccount(string type, T accountNumber, string name, double initialDeposit)
        {
            if (type == "saving")
            {
                SavingsAccount<T> account = new SavingsAccount<T>(name, accountNumber, initialDeposit, 5.0);
                accounts.Add(account);
                Console.WriteLine("Saving account created successfully");
            }
            else if (type == "current")
            {
                CurrentAccount<T> account = new CurrentAccount<T>(name, accountNumber, initialDeposit, 1000.0);
                accounts.Add(account);
                Console.WriteLine("Current account created successfully");
            }
            else
            {
                Console.WriteLine("Invalid account type");
            }
        }

        public BankAccount<T> FindAccount(T accountNumber)
        {
            foreach (var account in accounts)
            {
                if (EqualityComparer<T>.Default.Equals(account.Acc_no, accountNumber))
                {
                    return account;
                }
            }
            Console.WriteLine("Account not found");
            return null;
        }

        public void CloseAccount(T accountNumber)
        {
            BankAccount<T> accountToClose = FindAccount(accountNumber);
            if (accountToClose != null)
            {
                if (accountToClose.Balance == 0)
                {
                    accounts.Remove(accountToClose);
                    Console.WriteLine("Account closed successfully");
                }
                else
                {
                    Console.WriteLine("Error: balance must be 0 to close the account.");
                }
            }
        }

        public void ListAllAccounts()
        {
            Console.WriteLine("--- All Accounts ---");
            foreach (BankAccount<T> acc in accounts)
            {
                Console.WriteLine($"Account Number: {acc.Acc_no}, Name: {acc.Owner_name}, Balance: {acc.Balance}");
            }
        }

        public void RecordTransaction(int id, TransactionType type, double amount, BankAccount<T> account)
        {
            Transaction<T> newTrans = new Transaction<T>(id, type, amount, account);
            transactions.Add(newTrans);
        }

        public void GenerateAccountSummary(T accountNumber)
        {
            BankAccount<T> acc = FindAccount(accountNumber);
            if (acc != null)
            {
                Console.WriteLine($"--- Summary for Account {acc.Acc_no} ---");
                Console.WriteLine($"Name: {acc.Owner_name}");
                Console.WriteLine($"Total Balance: {acc.Balance}");

                Console.WriteLine("Transactions:");
                foreach (Transaction<T> t in acc.TransactionHistory)
                {
                    
                    if (EqualityComparer<T>.Default.Equals(t.AssociatedAccountNumber.Acc_no, accountNumber))
                    {
                        t.DisplayInfo();
                    }
                }
            }
        }

        public List<BankAccount<T>> GetAllAccounts()
        {
            return accounts;
        }

        public void SaveSystemData(string filename)
        {
            DataManager<T> dm = new DataManager<T>();
            dm.SaveData(accounts, filename);
        }

        public void LoadSystemData(string filename)
        {
            DataManager<T> dm = new DataManager<T>();
            dm.LoadData(accounts, filename);
        }

        public bool TransferFunds(T fromAccNo, T toAccNo, double amount)
        {
            if (amount <= 0) return false;

            BankAccount<T> fromAcc = FindAccount(fromAccNo);
            BankAccount<T> toAcc = FindAccount(toAccNo);

            if (fromAcc == null || toAcc == null)
            {
                return false;
            }

            double oldFromBalance = fromAcc.Balance;
            fromAcc.withdraw(amount);

            if (fromAcc.Balance < oldFromBalance)
            {
                toAcc.deposit(amount);

                RecordTransaction(transactions.Count + 1, TransactionType.Withdrawal, amount, fromAcc);
                RecordTransaction(transactions.Count + 1, TransactionType.Deposit, amount, toAcc);

                return true;
            }

            return false;
        }
    }
}