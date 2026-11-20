using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagmentApp.DTOs
{
    public class BookCreateDto
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string Isbn { get; set; } = null!;

        [Range(1000, 2100)]
        public int PublishedYear { get; set; }

        [Required]
        public int AuthorId { get; set; }
    }
}