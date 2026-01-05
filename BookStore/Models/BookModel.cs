using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public enum Genre
    {
        Fiction,
        NonFiction,
        ScienceFiction,
        Fantasy,
        Mystery,
        Romance,
        Biography
    }

    public class BookModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Title")]
        [MaxLength(100)]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Author")]
        public int AuthorId { get; set; }

        [ForeignKey("AuthorId")]
        public AuthorModel? Author { get; set; }

        [Display(Name = "Publisher")]
        public int? PublisherId { get; set; }

        [ForeignKey("PublisherId")]
        public PublisherModel? Publisher { get; set; }

        [Display(Name = "Genre")]
        public Genre Genre { get; set; }

        [Display(Name = "Price")]
        [Range(0, 1000)]
        public decimal Price { get; set; }

        [Display(Name = "Published")]
        public DateTime PublishDate { get; set; }

        [Display(Name = "In Stock")]
        public bool InStock { get; set; }
    }
}