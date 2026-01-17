
using System;

namespace ConsoleApp;

public class BankAccount
{
   private string _schet;
   private int _balance;

   public BankAccount(string schet,int balance)
    {
        _schet=schet;
        _balance=balance;
    } 
    public int Deposit(int deposit)
    {

        _balance+=deposit;
        Console.WriteLine($"NEw Balance -{_balance}");
        
        return _balance;
    }
    public void Withdraw(int ammount)
    {
        if (ammount > _balance)
        {
            Console.WriteLine("Ndastatochno sredstv ");

        }
        else
        {
            _balance-=ammount ;
            
        } 
    }
    public void ShowBalance()
    {
        Console.WriteLine("Tekushiy balans " +_balance);
    }

}

