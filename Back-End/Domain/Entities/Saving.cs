using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Saving : Account
    {
        public double InterestRate { get; private set; }
        public double WithdrawalLimit { get; private set; }
        public double WithdrawalLeft { get; private set; }

        public Card Card { get; private set; }

        public Saving() { }

        public Saving(int userId, string number, string agency, string password, TypeAccount typeAccount, double interesRate, double withdrawalLimit)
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
            InterestRate = interesRate;
            WithdrawalLimit = withdrawalLimit;
            WithdrawalLeft = 0;
        }
    }
}
