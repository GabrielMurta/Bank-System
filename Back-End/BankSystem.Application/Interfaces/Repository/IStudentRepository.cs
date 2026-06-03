using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Application.Interfaces.Repository
{
    public interface IStudentRepository
    {
        Task CreateAsync(Student account);
        Task UpdateAsync(Student account);
        Task DeleteAsync(Student account);
        Task<List<Student>> ListAsync();
        Task<Student> GetByIdAsync(int id);
    }
}
