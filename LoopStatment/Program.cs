using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoopStatment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int num = 1;
            //Console.WriteLine("Even numbers");
            //while (num <= 11)
            //{
            //    if(num % 2 == 0)
            //    {
            //        Console.WriteLine(num);
            //    }
            //    num++;
            //}
            //int secretNum = 7;
            //int guess = 0;
            //Console.WriteLine("Guess the secret number between 1 and 10");
            //while(guess != secretNum) //0!=7 //t
            //{
            //    Console.WriteLine("Enter your guess number: "); //8
            //    guess = Convert.ToInt32(Console.ReadLine());

            //    if(guess < secretNum)//8<7
            //    {
            //        Console.WriteLine("Too Low! Try again");
            //    }
            //    else if(guess > secretNum)//8>7
            //    {
            //        Console.WriteLine("Too High! Try again");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Congratulatoins! You guessed it");
            //    }
            //}
            //Do while
            //Console.WriteLine("Print numbers:");
            //int i = 11;
            //do
            //{
            //    Console.WriteLine("i: "+i);
            //    i++;//11+1
            //}
            //while (i <= 10);
            //double balance = 1000;
            //int choice;

            //do
            //{
            //    Console.WriteLine("\nATM Menu: ");
            //    Console.WriteLine("1: Check Balance");
            //    Console.WriteLine("2: Deposite");
            //    Console.WriteLine("3: Withdraw");
            //    Console.WriteLine("4: Exit");

            //    Console.WriteLine("Enter your choice: ");
            //    choice = Convert.ToInt32(Console.ReadLine());

            //    switch (choice) {
            //        case 1:
            //            Console.WriteLine("Your Balance: RS" + balance);
            //            break;
            //        case 2:
            //            Console.WriteLine("Enter amount to deposite: RS");
            //            double deposite = double.Parse(Console.ReadLine());
            //            balance += deposite; //balance = balnce +deposite
            //            Console.WriteLine("Deposite RS"+deposite);
            //            break;
            //        case 3:
            //            Console.WriteLine("Enter amount to Withdraw: RS");
            //            double withdraw = double.Parse(Console.ReadLine());
            //            balance -= withdraw; //balance = balnce - withdraw
            //            Console.WriteLine("Withdraw RS" + withdraw);
            //            break;
            //        case 4:
            //            Console.WriteLine("Thankyou for using our ATM! ");
            //            break;
            //        default:
            //            Console.WriteLine("INvalid choice!");
            //            break;

            //    }
            //} while (choice != 4);


            //Continue
            for (int i = 1; i <= 10; i++) {
                if(i == 3)
                {
                    continue;
                }
                Console.WriteLine("i: " + i);
            }
        }
    }
}
