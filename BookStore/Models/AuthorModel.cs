using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BookStore.Models
{
    public class AuthorModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Display(Name = "Birth Date")]
        public DateTime? BirthDate { get; set; }

        [Display(Name = "Nationality")]
        [MaxLength(50)]
        public string? Nationality { get; set; }

        [Display(Name = "Email")]
        [EmailAddress]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Display(Name = "Website")]
        [Url]
        [MaxLength(100)]
        public string? Website { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; }

        public ICollection<BookModel> Books { get; set; } = new List<BookModel>();
    }
}