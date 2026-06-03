using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Application.Interfaces.Repository
{
    public interface ICheckingRepository
    {
        Task CreateAsync(Checking account);
        Task UpdateAsync(Checking account);
        Task DeleteAsync(Checking account);
        Task<List<Checking>> ListAsync();
        Task<Checking> GetByIdAsync(int id);
    }
}
