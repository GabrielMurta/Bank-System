using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Card
    {
        public int Id { get; private set; }
        public string Number { get; private set; }
        public string Pin { get; private set; }
        public DateTime ExpirationDate { get; private set; }
        public bool ActivateCredit { get; private set; }
        public double CreditLimit { get; private set; }
        public double CreditSpend { get; private set; }

        public int AccountId { get; private set; }
        public Account Account { get; private set; }

        public Card () { }


    }
}
