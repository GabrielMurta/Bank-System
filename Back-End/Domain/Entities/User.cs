using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace Domain.Entities
{
    public class User
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Cpf { get; private set; }
        public string Phone { get; private set; }
        public string Email { get; private set; }
        public List<Account> Accounts { get; private set; }
        public bool IsActive { get; private set; }

        public User () { }

        public User(string name, string cpf, string phone, string email)
        {
            Name = name;
            Cpf = cpf;
            Phone = phone;
            Email = email;
            Accounts = new List<Account>();
            IsActive = true;
        }

        public void Update(string name, string cpf, string phone, string email)
        {
            Name = name;
            Cpf = cpf;
            Phone = phone;
            Email = email;
        }

        public void Desactivate()
        {
            IsActive = false;
        }

        public void Activate()
        {
            IsActive = true;
        }
    }
}
