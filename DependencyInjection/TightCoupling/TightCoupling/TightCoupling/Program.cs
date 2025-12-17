using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TightCoupling
{
    class CurrentAccount
    {
        public void printDetails()
        {
            Console.WriteLine("Details Of Current Account");
        }
    }
    class SavingAccount
    {
        public void printDetails()
        {
            Console.WriteLine("Details Of Saving Account");
        }
    }
    class Account
    {
        CurrentAccount ca = new CurrentAccount();
        SavingAccount sa = new SavingAccount();

        public void printAccounts()
        {
            ca.printDetails();
            sa.printDetails();
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Account a = new Account();
            a.printAccounts();
            Console.ReadLine();
        }
    }
}
