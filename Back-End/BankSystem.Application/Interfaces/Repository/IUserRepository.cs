using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Application.Interfaces.Repository
{
    public interface IUserRepository
    {
        Task CreateAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(User user);
        Task<List<User>> ListAsync();
        Task<User> GetById(int id);
    }
}
