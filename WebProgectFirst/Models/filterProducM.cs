namespace WebProgectFirst.Models
{
    public record filterProducM(
        string name, decimal? minPrice, decimal? maxPrice, int? categoryId
        );
    
}
