using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace bankingExample
{
    internal class BankAccount
    {
        public string accountNumber;
        public double balance;

        public void Deposite(double amount)
        {
            balance += amount;
            Console.WriteLine("Deposite Amount is:" + amount);
            ShowBalance();
        }
        public void Withdraw(double amount)
        {
            if(balance >= amount)
            {
                balance -= amount; //balance = balance - amount
                Console.WriteLine("Withdraw: " + amount);
            }
            else
            {
                Console.WriteLine("Insufficient Balance");
            }
            ShowBalance();


        }
        public void ShowBalance()
        {
            Console.WriteLine("Current Balance: " + balance);
        }
        static void Main(string[] args)
        {
            BankAccount bkAccount = new BankAccount();
            //step 1
            Console.Write("Enter Account Number: ");
            bkAccount.accountNumber = Console.ReadLine();

            Console.Write("Enter Initial Balance: ");
            bkAccount.balance= Convert.ToDouble(Console.ReadLine());
            
            Console.WriteLine("\nWhat would you like to do");
            Console.WriteLine("1. Deposite");
            Console.WriteLine("2. WithDraw");
            Console.WriteLine("3. Check Balance");
            Console.Write("Enter Choice (1,2,3--)");

            string choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "1")
            {
                Console.WriteLine("Enter amount to deposite: ");
                double amt = Convert.ToDouble(Console.ReadLine());
                bkAccount.Deposite(amt);
            }
            else if (choice == "2")
            {
                Console.WriteLine("Enter amount to Withdraw: ");
                double amt = Convert.ToDouble(Console.ReadLine());
                bkAccount.Withdraw(amt);
            }
            else if (choice == "3") {
                bkAccount.ShowBalance();
            }
            else
            {
                Console.WriteLine("Invalid choice! please select 1,2,3");
            }
            Console.WriteLine("\nThankyou for using our bank system");


        }
    }
}
