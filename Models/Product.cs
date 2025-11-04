namespace BackendApier.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public string UrlSlug { get; set; }

        // Navigation property - a product can belong to many categories
        public List<Category> Categories { get; set; } = new List<Category>();
    }
}

