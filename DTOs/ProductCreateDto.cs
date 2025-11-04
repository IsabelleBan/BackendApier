namespace BackendApier.DTOs
{
    public class ProductCreateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public string UrlSlug { get; set; }
        public List<int>? Categories { get; set; }  // List of category IDs
    }
}
