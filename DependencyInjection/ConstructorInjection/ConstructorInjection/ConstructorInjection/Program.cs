using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConstructorInjection
{
    public interface IAccount
    {
        void printDetails();//Abstract Method
    }

    class CurrentAccount : IAccount
    {
        public void printDetails()//Abstract Method Then We Use public
        {
            Console.WriteLine("Details Of Current Account");
        }
    }

    class SavingAccount : IAccount
    {
        public void printDetails()//Abstract Method Then We Use public
        {
            Console.WriteLine("Details Of Saving Account");
        }
    }

    class Account
    {
        private IAccount account;

        public Account(IAccount account1111) //Parameterize Constructor (this time account1111 pass SavingAccount object or CurrentAccount object)
        {
            this.account = account1111;
        }

        public void printAccount()
        {
            account.printDetails();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IAccount ca = new CurrentAccount();//Amra Child Class(CurrentAccount) Ar Object A Parent(IAccount) Ar Referene Ar Moddhe Store Korte Pari
            //Account Class Directly CurrentAccount Class Ar Upor Dependent Na
            Account a = new Account(ca);
            a.printAccount();



            IAccount sa = new SavingAccount();//Amra Child Class(SavingAccount) Ar Object A Parent(IAccount) Ar Referene Ar Moddhe Store Korte Pari
            //Account Class Directly SavingAccount Class Ar Upor Dependent Na
            Account a2 = new Account(sa);
            a2.printAccount();

            Console.ReadLine();
        }
    }
}
