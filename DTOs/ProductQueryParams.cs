namespace AmazonApi.DTOs
{
    public class ProductQueryParams : PaginationParams
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SortBy { get; set; } = "Id";
        public string? SortOrder { get; set; } = "ASC"; // ASC or DESC
    }
}