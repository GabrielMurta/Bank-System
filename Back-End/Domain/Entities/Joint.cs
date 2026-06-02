    using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Joint : Account
    {
        public bool RequiredAllSignatures { get; private set; }

        public List<User> Holders { get; private set; }
        public List<Card> Cards { get; private set; }

        public Joint() { }

        public Joint(int userId, string number, string agency, string password, TypeAccount typeAccount, bool requiredAllSignatures)
        {
            UserId = userId;
            Number = number;
            Agency = agency;
            Balance = 0;
            Password = password;
            TypeAccount = typeAccount;
            TypeSituation = TypeSituation.Active;
            Transactions = new List<Transaction>();
            Holders = new List<User>();
            RequiredAllSignatures = requiredAllSignatures;
        }
    }
}
