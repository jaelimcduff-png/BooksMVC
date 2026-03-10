using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Books.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        [DisplayName("Category Name: "), Required(ErrorMessage = "Category Name Must Be Provided")]
        public string Name { get; set; }
        [DisplayName("Category Description: "), Required(ErrorMessage = "Category Description Must Be Provided")]
        public string Description { get; set; }
    }
}
