using System;
using System.Collections.Generic;
using System.Text;

namespace Bank_Console_App.Models
{
    public struct Money
    {
        public string Currency;
        public decimal Amount;

        public static Money operator +(Money a, Money b)
        {
            Money money = new Money();
            money.Amount = a.Amount + b.Amount;
            money.Currency = a.Currency;
            return money;
        }
        public static Money operator -(Money a, Money b)
        {
            Money money = new Money();
            money.Amount = a.Amount - b.Amount;
            money.Currency=a.Currency;
            return money;
        }
        public static bool operator <(Money a, Money b)
        {

            return a.Amount < b.Amount;
        }
        public static bool operator >(Money a, Money b)
        {

            return a.Amount > b.Amount;
        }
        public static bool operator >=(Money a, Money b)
        {

            return a.Amount >= b.Amount;
        }
        public static bool operator <=(Money a, Money b)
        {

            return a.Amount <= b.Amount;
        }
    }
}
