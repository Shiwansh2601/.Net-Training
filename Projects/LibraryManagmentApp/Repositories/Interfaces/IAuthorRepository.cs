using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagmentApp.Models;

namespace LibraryManagmentApp.Repositories.Interfaces
{
    public interface IAuthorRepository
    {
        // Read
    Task<IEnumerable<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(int id);

    // Create
    Task<Author> AddAsync(Author author);

    // Update
    Task UpdateAsync(Author author);

    // Delete
    Task DeleteAsync(int id);

    // Save
    Task<bool> SaveChangesAsync();
    }
}