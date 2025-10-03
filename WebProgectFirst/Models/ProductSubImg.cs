using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace WebProgectFirst.Models
{
   //[PrimaryKey(nameof(ProductId), nameof(SubImg))]
    public class ProductSubImg
    {
        public int ProductId { get; set; }
        public string SubImg { get; set; } = string.Empty;
    }
}
