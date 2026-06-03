using BankSystem.Application.Interfaces.Repository;
using BankSystem.Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Infrastructure.Repositories
{
    public class CardRepository : ICardRepository
    {
        private readonly AppDbContext _dbContext;

        public CardRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task CreateAsync(Card card)
        {
            await _dbContext.Cards.AddAsync(card);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Card card)
        {
            _dbContext.Cards.Update(card);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Card card)
        {
            _dbContext.Cards.Remove(card);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Card>> ListAsync()
        {
            return await _dbContext.Cards.ToListAsync();
        }

        public async Task<Card?> GetByIdAsync(int id)
        {
            return await _dbContext.Cards.FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
