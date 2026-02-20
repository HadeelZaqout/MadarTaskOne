using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Namespace
{
    public class CategoriesModel : PageModel
    {
        public void OnGet()
        {
        }

        public IActionResult OnGetFood()
        {
        return RedirectToPage("./Products", new {category="Food",handler ="Filter"});
        }

        public IActionResult OnGetToys()
        {
            return RedirectToPage("./Products", new { category = "Toys", handler = "Filter" });
        }

        public IActionResult OnGetHealth()
        {
            return RedirectToPage("./Products", new { category = "Health", handler = "Filter" });
        }

        public IActionResult OnGetCleaning()
        {
            return RedirectToPage("./Products", new { category = "Cleaning", handler = "Filter" });
        }

        public IActionResult OnGetDevices()
        {
            return RedirectToPage("./Products", new { category = "Devices", handler = "Filter" });
        }

        public IActionResult OnGetClothing()
        {
            return RedirectToPage("./Products", new { category = "Clothing", handler = "Filter" });
        }

        public IActionResult OnGetBeauty()
        {
            return RedirectToPage("./Products", new { category = "Beauty", handler = "Filter" });
        }
    }
}
