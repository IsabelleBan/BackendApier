namespace BackendApier.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string UrlSlug { get; set; }

        // Navigation property - a category can have many products
        public List<Product> Products { get; set; } = new List<Product>();
    }
}
