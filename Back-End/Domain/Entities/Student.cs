using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Student : Account
    {
        public string StudentId { get; private set; }
        public string Institution { get; private set; }
        public DateTime CourseEndDate { get; private set; }

        public Card Card { get; private set; }

        public Student() { }

        public Student(int userId, string number, string agency, string password, TypeAccount typeAccount, string studentId, string institution, DateTime courseEndDate)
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
            StudentId = studentId;
            Institution = institution;
            CourseEndDate = courseEndDate;
        }
    }
}
