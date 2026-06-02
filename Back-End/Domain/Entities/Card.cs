using Domain.Enums;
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
        public DateOnly ExpirationDate { get; private set; }
        public TypeCard TypeCard { get; private set; }

        public int AccountId { get; private set; }
        public Account Account { get; private set; }

        protected Card() { }

        public Card(string number, string pin, TypeCard typeCard, int accountId)
        {
            Number = number;
            Pin = pin;
            ExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(5);
            TypeCard = typeCard;
            AccountId = accountId;
        }
    }
}
