using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Application.Interfaces.Repository
{
    public interface ISavingRepository
    {
        Task CreateAsync(Saving account);
        Task UpdateAsync(Saving account);
        Task DeleteAsync(Saving account);
        Task<List<Saving>> ListAsync();
        Task<Saving> GetByIdAsync(int id);
    }
}
