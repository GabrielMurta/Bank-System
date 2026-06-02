using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public abstract class Account
    {
        public int Id { get; protected set; }
        public string Number { get; protected set; }
        public string Agency { get; protected set; }
        public double Balance { get; protected set; }
        public string Password { get; protected set; }
        public DateTime CreatedAt { get; protected set; }
        public TypeAccount TypeAccount { get; protected set; }
        public TypeSituation TypeSituation { get; protected set; }
        public List<Transaction> Transactions { get; protected set; }

        public int UserId { get; protected set; }
        public User User { get; protected set; }
        
        public Account () { }

        public void Block()
        {
            TypeSituation = TypeSituation.Blocked;
        }

        public void Activate()
        {
            TypeSituation = TypeSituation.Active;
        }

        public void Disable()
        {
            TypeSituation = TypeSituation.Disable;
        }

    }
}
