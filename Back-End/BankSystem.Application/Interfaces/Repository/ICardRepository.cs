using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Application.Interfaces.Repository
{
    public interface ICardRepository
    {
        Task CreateAsync(Card card);
        Task UpdateAsync(Card card);
        Task DeleteAsync(Card card);
        Task<List<Card>> ListAsync();
        Task<Card> GetByIdAsync(int id);
    }
}
