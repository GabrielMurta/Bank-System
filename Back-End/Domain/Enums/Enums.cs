using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums
{
    public enum TypeAccount { Cheking, Saving, Joint, Student, Business }
    public enum TypeSituation { Blocked, Active, Disable }
    public enum TypeStatus { Falied, Completed, Refund }
    public enum TypeTransaction { Withdrawal, Deposit, Transfer, Payment }
    public enum TypeCard { Debit, Debit_and_Credit, Withdrawal_Only }
}
