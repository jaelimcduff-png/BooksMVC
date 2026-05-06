using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Books.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }
        [DisplayName("Book Title")]
	
		public string BookTitle { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        [DisplayName("Image Url")]
	
		public string? ImgUrl { get; set; }
	
		[DisplayName("Category")]

		public int CategoryID { get; set; }
	
		[ForeignKey("CategoryID")]
        [ValidateNever] 
        public Category? Category { get; set; }//Navigational Property
    }
}
