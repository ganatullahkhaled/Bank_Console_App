using Bank_Console_App.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank_Console_App.Services
{
    public class AlertService
    {
        public void OnLowBalance(Account acc)
        {
            Console.WriteLine($"Warning: Low balance on your account, Balance: {acc.Balance}");
        }
    }
}
