using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagmentApp.Models;

namespace LibraryManagmentApp.Repositories.Interfaces
{
    public interface IBookRepository
    {
        // Read
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);

    // Create
    Task<Book> AddAsync(Book book);

    // Update
    Task UpdateAsync(Book book);

    // Delete
    Task DeleteAsync(int id);

    // Save
    Task<bool> SaveChangesAsync();
    }
}