using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LibraryManagmentApp.Models;
using LibraryManagmentApp.Repositories.Interfaces;

namespace LibraryManagmentApp.Repositories.Implementations
{
  public class AuthorRepository : IAuthorRepository
  {
   private readonly LibraryMgtContext _context;

    public AuthorRepository(LibraryMgtContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Author>> GetAllAsync()
    {
        return await _context.Authors.ToListAsync();
    }

    public async Task<Author?> GetByIdAsync(int id)
    {
        return await _context.Authors.FindAsync(id);
    }

    public async Task<Author> AddAsync(Author author)
    {
        await _context.Authors.AddAsync(author);
        return author;
    }

    public Task UpdateAsync(Author author)
    {
        _context.Authors.Update(author);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author != null)
        {
            _context.Authors.Remove(author);
        }
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }


  }
}