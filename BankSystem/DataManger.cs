using System;
using System.Collections.Generic;
using System.IO;

namespace BankSystem
{
    internal class DataManager<T>
    {
        public void SaveData(List<BankAccount<T>> accounts, string filename)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filename))
                {
                    foreach (BankAccount<T> acc in accounts)
                    {
                      
                        if (acc is SavingsAccount<T> sa)
                        {
                            sw.WriteLine($"ACC,Saving,{sa.Acc_no},{sa.Owner_name},{sa.Balance},{sa.InterestRate}");
                        }
                        else if (acc is CurrentAccount<T> ca)
                        {
                            sw.WriteLine($"ACC,Current,{ca.Acc_no},{ca.Owner_name},{ca.Balance},{ca.OverdraftLimit}");
                        }

                        
                        foreach (var txn in acc.TransactionHistory)
                        {
                            sw.WriteLine($"TXN,{acc.Acc_no},{txn.TransactionID},{txn.Type},{txn.Amount},{txn.TransactionDate}");
                        }
                    }
                }
                Console.WriteLine("Data and transactions saved successfully.");
            }
            catch (IOException e) 
            {
                Console.WriteLine("File access error during save: " + e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Unexpected error saving data: " + e.Message);
            }
        }

        public void LoadData(List<BankAccount<T>> accounts, string filename)
        {
            try
            {
                if (!File.Exists(filename))
                {
                   
                    throw new FileNotFoundException("Save file does not exist. Starting fresh.");
                }

                accounts.Clear();
                using (StreamReader sr = new StreamReader(filename))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        string[] data = line.Split(',');
                        string recordType = data[0];

                        if (recordType == "ACC")
                        {
                          
                            string accType = data[1];
                            T accNum = (T)(object)data[2];
                            string name = data[3];
                            double balance = double.Parse(data[4]);

                            if (accType == "Saving")
                            {
                                double interestRate = double.Parse(data[5]);
                                accounts.Add(new SavingsAccount<T>(name, accNum, balance, interestRate));
                            }
                            else if (accType == "Current")
                            {
                                double overdraftLimit = double.Parse(data[5]);
                                accounts.Add(new CurrentAccount<T>(name, accNum, balance, overdraftLimit));
                            }
                        }
                        else if (recordType == "TXN")
                        {
                           
                            T accNum = (T)(object)data[1];
                            int txnId = int.Parse(data[2]);
                            TransactionType type = (TransactionType)Enum.Parse(typeof(TransactionType), data[3]);
                            double amount = double.Parse(data[4]);
                            DateTime date = DateTime.Parse(data[5]);

                            BankAccount<T> account = accounts.Find(a => EqualityComparer<T>.Default.Equals(a.Acc_no, accNum));
                            if (account != null)
                            {
                                Transaction<T> restoredTxn = new Transaction<T>(txnId, type, amount, account);
                                restoredTxn.TransactionDate = date; 
                                account.TransactionHistory.Add(restoredTxn);
                            }
                        }
                    }
                }
                Console.WriteLine("Data and transactions loaded successfully.");
            }
            catch (FileNotFoundException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (FormatException) 
            {
                Console.WriteLine("Error: The save file contains corrupted or improperly formatted data.");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error loading data: " + e.Message);
            }
        }
    }
}
