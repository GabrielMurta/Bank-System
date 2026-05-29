using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Cheking : Account
    {
        public List<Card> Cards { get; private set; }

        public Cheking() { }

        public Cheking(int userId, string number, string agency, string password, TypeAccount typeAccount)
        {
            UserId = userId;
            Number = number;
            Agency = agency;
            Balance = 00.00;
            Password = password;
            CreatedAt = DateTime.Now;
            TypeAccount = typeAccount;
            TypeSituation = TypeSituation.Active;
            Transactions = new List<Transaction>();
            Cards = new List<Card>();
        }
    }
}
