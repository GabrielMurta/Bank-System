using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Transaction
    {
        public int Id { get; private set; }
        public double Value { get; private set; }
        public DateTime MadeOn { get; private set; }
        public string OriginAccount { get; private set; }
        public string DestinyAccount { get; private set; }
        public string Agency { get; private set; }
        public TypeTransaction TypeTransaction { get; private set; }
        public TypeStatus TypeStatus { get; private set; }

        public int AccountId { get; private set; }
        public Account Account { get; private set; }

        
    }
}
