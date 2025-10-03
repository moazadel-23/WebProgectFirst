using Microsoft.EntityFrameworkCore;

namespace WebProgectFirst.Models
{
     //[PrimaryKey(nameof(ProductId), nameof(Color))]
    public class ProductColor
    {
        public int ProductId { get; set; }
        public string Color { get; set; } = string.Empty;
    }
}
