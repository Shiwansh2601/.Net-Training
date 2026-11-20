using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagmentApp.DTOs
{
    public class BookDetailsDto
    {
        public int BookId { get; set; }
        public string Title { get; set; } = null!;
        public string Isbn { get; set; } = null!;
        public int PublishedYear { get; set; }

        // Flattened author details
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = null!;
        public string AuthorEmail { get; set; } = null!;
    }
}