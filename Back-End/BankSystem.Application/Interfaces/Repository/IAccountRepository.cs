using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Application.Interfaces.Repository
{
    public interface IAccountRepository
    {
        Task CreateAsync(Account account);
        Task UpdateAsync(Account account);
        Task DeleteAsync(Account account);
        Task<List<Account>> ListAsync();
        Task<Account> GetById();
    }
}
