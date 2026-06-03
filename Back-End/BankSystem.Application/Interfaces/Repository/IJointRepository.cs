using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Application.Interfaces.Repository
{
    public interface IJointRepository
    {
        Task CreateAsync(Joint account);
        Task UpdateAsync(Joint account);
        Task DeleteAsync(Joint account);
        Task<List<Joint>> ListAsync();
        Task<Joint> GetByIdAsync(int id);
    }
}
