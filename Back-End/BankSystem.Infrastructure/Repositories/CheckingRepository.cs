using BankSystem.Application.Interfaces.Repository;
using BankSystem.Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Infrastructure.Repositories
{
    public class CheckingRepository : ICheckingRepository
    {
        private readonly AppDbContext _dbContext;

        public CheckingRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task CreateAsync(Checking account)
        {
            await _dbContext.ChekingAccounts.AddAsync(account);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Checking account)
        {
            _dbContext.ChekingAccounts.Update(account);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Checking account)
        {
            _dbContext.ChekingAccounts.Remove(account);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Checking>> ListAsync()
        {
            return await _dbContext.ChekingAccounts.ToListAsync();
        }

        public async Task<Checking?> GetByIdAsync(int id)
        {
            return await _dbContext.ChekingAccounts.FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
