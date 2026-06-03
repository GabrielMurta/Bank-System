using BankSystem.Application.Interfaces.Repository;
using BankSystem.Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Infrastructure.Repositories
{
    public class JointRepository : IJointRepository
    {
        private readonly AppDbContext _dbContext;

        public JointRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task CreateAsync(Joint account)
        {
            await _dbContext.JointAccounts.AddAsync(account);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Joint account)
        {
            _dbContext.JointAccounts.Update(account);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Joint account)
        {
            _dbContext.JointAccounts.Remove(account);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Joint>> ListAsync()
        {
            return await _dbContext.JointAccounts.ToListAsync();
        }

        public async Task<Joint?> GetByIdAsync(int id)
        {
            return await _dbContext.JointAccounts.FirstOrDefaultAsync(j => j.Id == id);
        }
    }
}
