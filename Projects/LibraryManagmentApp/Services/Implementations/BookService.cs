using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagmentApp.DTOs;
using LibraryManagmentApp.Models;
using LibraryManagmentApp.Repositories.Interfaces;
using LibraryManagmentApp.Services.Interfaces;

namespace LibraryManagmentApp.Services.Implementations;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;

    public BookService(IBookRepository bookRepository, IAuthorRepository authorRepository)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
    }

    public async Task<IEnumerable<BookDetailsDto>> GetAllBooksAsync()
    {
        var books = await _bookRepository.GetAllAsync();
        var authors = (await _authorRepository.GetAllAsync()).ToDictionary(a => a.AuthorId);

        return books.Select(b => new BookDetailsDto
        {
            BookId = b.BookId,
            Title = b.Title,
            Isbn = b.Isbn,
            PublishedYear = b.PublishedYear,
            AuthorId = b.AuthorId,
            AuthorName = authors.TryGetValue(b.AuthorId, out var author) ? author.Name : "Unknown",
            AuthorEmail = author?.Email ?? "Unknown"
        }).ToList();
    }

    public async Task<BookDetailsDto?> GetBookByIdAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null) return null;

        var author = await _authorRepository.GetByIdAsync(book.AuthorId);

        return new BookDetailsDto
        {
            BookId = book.BookId,
            Title = book.Title,
            Isbn = book.Isbn,
            PublishedYear = book.PublishedYear,
            AuthorId = book.AuthorId,
            AuthorName = author?.Name ?? "Unknown",
            AuthorEmail = author?.Email ?? "Unknown"
        };
    }

    public async Task<BookDetailsDto> CreateBookAsync(BookCreateDto dto)
    {
        // Validation: Verify author exists before creating book
        var author = await _authorRepository.GetByIdAsync(dto.AuthorId);
        if (author == null)
        {
            throw new ArgumentException($"Author with ID {dto.AuthorId} does not exist.");
        }

        var book = new Book
        {
            Title = dto.Title,
            Isbn = dto.Isbn,
            PublishedYear = dto.PublishedYear,
            AuthorId = dto.AuthorId
        };

        await _bookRepository.AddAsync(book);
        await _bookRepository.SaveChangesAsync();

        return new BookDetailsDto
        {
            BookId = book.BookId,
            Title = book.Title,
            Isbn = book.Isbn,
            PublishedYear = book.PublishedYear,
            AuthorId = author.AuthorId,
            AuthorName = author.Name,
            AuthorEmail = author.Email
        };
    }

    public async Task<bool> UpdateBookAsync(int id, BookCreateDto dto)
    {
        var existingBook = await _bookRepository.GetByIdAsync(id);
        if (existingBook == null) return false;

        var author = await _authorRepository.GetByIdAsync(dto.AuthorId);
        if (author == null)
        {
            throw new ArgumentException($"Author with ID {dto.AuthorId} does not exist.");
        }

        existingBook.Title = dto.Title;
        existingBook.Isbn = dto.Isbn;
        existingBook.PublishedYear = dto.PublishedYear;
        existingBook.AuthorId = dto.AuthorId;

        await _bookRepository.UpdateAsync(existingBook);
        return await _bookRepository.SaveChangesAsync();
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var existingBook = await _bookRepository.GetByIdAsync(id);
        if (existingBook == null) return false;

        await _bookRepository.DeleteAsync(id);
        return await _bookRepository.SaveChangesAsync();
    }
}