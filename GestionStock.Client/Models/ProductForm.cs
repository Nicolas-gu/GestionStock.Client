using System.ComponentModel.DataAnnotations;

namespace GestionStock.Client.Models
{
    public class ProductForm
    {

        // Validation client

        [Required]
        [MaxLength(255)]
        public required string Name { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int Quantity { get; set; }
        public List<int> Categories { get; set; } = [4];



    }
}
