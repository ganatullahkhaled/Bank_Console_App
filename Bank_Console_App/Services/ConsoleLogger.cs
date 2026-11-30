using Bank_Console_App.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank_Console_App.Services
{
    public class ConsoleLogger
    {
        public void OnBalanceChanged(Account acc, decimal amount)
        {
            Console.WriteLine($"Account {acc.Id} changed by {amount}");

        }
    }
}
