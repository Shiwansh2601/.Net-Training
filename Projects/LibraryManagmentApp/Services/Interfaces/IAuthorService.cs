using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagmentApp.DTOs;

namespace LibraryManagmentApp.Services.Interfaces
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorDto>> GetAllAuthorsAsync();
    Task<AuthorDto?> GetAuthorByIdAsync(int id);
    Task<AuthorDto> CreateAuthorAsync(AuthorDto dto);
    Task<bool> UpdateAuthorAsync(int id, AuthorDto dto);
    Task<bool> DeleteAuthorAsync(int id);
    }
}