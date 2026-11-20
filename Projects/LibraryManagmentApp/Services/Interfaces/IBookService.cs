using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagmentApp.DTOs;

namespace LibraryManagmentApp.Services.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDetailsDto>> GetAllBooksAsync();
        Task<BookDetailsDto?> GetBookByIdAsync(int id);
        Task<BookDetailsDto> CreateBookAsync(BookCreateDto dto);
        Task<bool> UpdateBookAsync(int id, BookCreateDto dto);
        Task<bool> DeleteBookAsync(int id);
    }
}