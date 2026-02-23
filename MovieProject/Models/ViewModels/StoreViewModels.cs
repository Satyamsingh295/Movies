using MovieApp.Models.Entities;

namespace MovieApp.Models.ViewModels
{
    public class StoreIndexViewModel
    {
        public List<Product> Products { get; set; }
        public Product FeaturedProduct { get; set; }
        public List<string> Categories { get; set; }
        public string CurrentCategory { get; set; }
        public string CurrentSort { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }

    public class ProductDetailsViewModel
    {
        public Product Product { get; set; }
        public List<Product> RelatedProducts { get; set; }
    }

    public class CartViewModel
    {
        public List<CartItem> Items { get; set; }
        public decimal Subtotal => Items?.Sum(i => i.Product.Price * i.Quantity) ?? 0;
        public decimal Tax => Subtotal * 0.1m;
        public decimal Total => Subtotal + Tax;
    }
}