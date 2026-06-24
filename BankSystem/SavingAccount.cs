using System;

namespace BankSystem
{
    public class SavingsAccount<T> : BankAccount<T>
    {
        protected double interestRate;

        public SavingsAccount(string name, T number, double initialBalance, double rate)
            : base(number, name, initialBalance)
        {
            InterestRate = rate;
        }

        public double InterestRate
        {
            get { return interestRate; }
            set
            {
                if (value > 0)
                { interestRate = value; }
                else
                {
                    Console.WriteLine("error in interest rate must be positive");
                }
            }
        }

        public override void withdraw(double amount)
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
            base.withdraw(amount);
        }

        public void CalculateInterest()
        {
            double interest = Balance * InterestRate / 100;
            deposit(interest); 
            Console.WriteLine($"Successfully applied ${interest:F2} in interest to account {acc_no}.");
        }

        
        public override void ApplyAccountPolicy()
        {
            if (Balance < 500)
            { Console.WriteLine("Balance below minimum (500$)"); }
            else
            { Console.WriteLine("Policy satisfied"); }
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Interest Rate: " + (interestRate) + "%");
        }

        public override void DisplayCompanyPolicy()
        {
            Console.WriteLine("Saving account policy: \n1. Minimum balance must be maintained.\n2. Interest is calculated annually.\n3. Withdrawals are limited to a certain number per month.");
        }
    }
}
