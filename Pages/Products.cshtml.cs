using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp.Models;

namespace MyApp.Namespace
{
    public class ProductsModel : PageModel
    {
        public List<Product> listproduct { get; set; }

        private List<Product> LoadProducts()
        {
            return new List<Product> {
                new Product { Title = "Apple", Category = "Food", Price = 1.5 },
                new Product { Title = "Milk", Category = "Food", Price = 3 },
                new Product { Title = "Shampoo", Category = "Beauty", Price = 4.30 },
                new Product { Title = "Bread", Category = "Food", Price = 1.00 },
                new Product { Title = "Soap", Category = "Beauty", Price = 2.50 },
            };
        }
        public void OnGet()
        {
            listproduct = LoadProducts();
        }

        public void OnGetFilter(string category)
        {
            listproduct = LoadProducts()
                .Where(p => p.Category == category)
                .ToList();
        }

        public void OnPost(string title)
        {
            listproduct = LoadProducts()
                .Where(p => p.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
