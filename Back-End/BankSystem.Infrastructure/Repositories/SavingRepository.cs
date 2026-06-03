using BankSystem.Application.Interfaces.Repository;
using BankSystem.Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Infrastructure.Repositories
{
    public class SavingRepository : ISavingRepository
    {
        private readonly AppDbContext _dbContext;

        public SavingRepository(AppDbContext dbcontext)
        {
            _dbContext = dbcontext;
        }

        public async Task CreateAsync(Saving account)
        {
            await _dbContext.SavingAccounts.AddAsync(account);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Saving account)
        {
            _dbContext.SavingAccounts.Update(account);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Saving account)
        {
            _dbContext.SavingAccounts.Remove(account);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Saving>> ListAsync()
        {
            return await _dbContext.SavingAccounts.ToListAsync();
        }

        public async Task<Saving?> GetByIdAsync(int id)
        {
            return await _dbContext.SavingAccounts.FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
