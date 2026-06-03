using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Checking : Account
    {
        public bool ActivateCredit { get; private set; }
        public double CreditLimit { get; private set; }
        public double CreditSpend { get; private set; }

        public Card Card { get; private set; }

        public Checking() { }

        public Checking(int userId, string number, string agency, string password, TypeAccount typeAccount)
        {
            UserId = userId;
            Number = number;
            Agency = agency;
            Balance = 0;
            Password = password;
            CreatedAt = DateTime.Now;
            TypeAccount = typeAccount;
            TypeSituation = TypeSituation.Active;
            Transactions = new List<Transaction>();
            ActivateCredit = false;
            CreditLimit = 0;
            CreditSpend = 0;
        }
    }
}
