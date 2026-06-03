using BankSystem.Application.Interfaces.Repository;
using BankSystem.Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _dbContext;

        public StudentRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task CreateAsync(Student account)
        {
            await _dbContext.StudentAccounts.AddAsync(account);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Student account)
        {
             _dbContext.StudentAccounts.Update(account);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Student account)
        {
            _dbContext.StudentAccounts.Remove(account);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Student>> ListAsync()
        {
            return await _dbContext.StudentAccounts.ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _dbContext.StudentAccounts.FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
