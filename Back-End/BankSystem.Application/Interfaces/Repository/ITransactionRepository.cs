using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Application.Interfaces.Repository
{
    public interface ITransactionRepository
    {
        Task CreateAsync(Transaction transaction);
        Task UpdateAsync(Transaction transaction);
        Task DeleteAsync(Transaction transaction);
        Task<List<Transaction>> ListAsync();
        Task<Transaction> GetByIdAsync(int id);
    }
}
