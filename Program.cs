using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_79
{
    internal class Program
    {
        static void Deposit(ref double balance, double amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("the number is nagative ");
                return;
            }
            balance += amount;


        }
        static void Withdrow(ref double balance, double amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("the number is nagative ");
                return;
            }
            if (balance >= amount)
            {
                balance -= amount;
            }
            else
            {
                Console.WriteLine("insufficient funds");
            }
        }
        static void Main(string[] args)
        {
            double balance = 1000;

            Withdrow(ref balance, 200);
            Console.WriteLine(balance);

            Deposit(ref balance, 500);
            Console.WriteLine(balance);

            Withdrow(ref balance, 1500);
            Console.WriteLine(balance);

        }
    }
}
