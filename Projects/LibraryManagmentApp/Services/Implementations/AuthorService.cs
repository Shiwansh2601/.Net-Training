using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagmentApp.DTOs;
using LibraryManagmentApp.Models;
using LibraryManagmentApp.Repositories.Interfaces;
using LibraryManagmentApp.Services.Interfaces;

namespace LibraryManagmentApp.Services.Implementations;

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _authorRepository;

    public AuthorService(IAuthorRepository authorRepository)
    {
        _authorRepository = authorRepository;
    }

    public async Task<IEnumerable<AuthorDto>> GetAllAuthorsAsync()
    {
        var authors = await _authorRepository.GetAllAsync();

        return authors.Select(a => new AuthorDto
        {
            AuthorId = a.AuthorId,
            Name = a.Name,
            Email = a.Email
        }).ToList();
    }

    public async Task<AuthorDto?> GetAuthorByIdAsync(int id)
    {
        var author = await _authorRepository.GetByIdAsync(id);
        if (author == null) return null;

        return new AuthorDto
        {
            AuthorId = author.AuthorId,
            Name = author.Name,
            Email = author.Email
        };
    }

    public async Task<AuthorDto> CreateAuthorAsync(AuthorDto dto)
    {
        var author = new Author
        {
            Name = dto.Name,
            Email = dto.Email
        };

        await _authorRepository.AddAsync(author);
        await _authorRepository.SaveChangesAsync();

        dto.AuthorId = author.AuthorId;
        return dto;
    }

    public async Task<bool> UpdateAuthorAsync(int id, AuthorDto dto)
    {
        var existingAuthor = await _authorRepository.GetByIdAsync(id);
        if (existingAuthor == null) return false;

        existingAuthor.Name = dto.Name;
        existingAuthor.Email = dto.Email;

        await _authorRepository.UpdateAsync(existingAuthor);
        return await _authorRepository.SaveChangesAsync();
    }

    public async Task<bool> DeleteAuthorAsync(int id)
    {
        var existingAuthor = await _authorRepository.GetByIdAsync(id);
        if (existingAuthor == null) return false;

        await _authorRepository.DeleteAsync(id);
        return await _authorRepository.SaveChangesAsync();
    }
}