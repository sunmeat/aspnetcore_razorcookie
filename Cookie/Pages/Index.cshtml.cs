using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cookie.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnGet()
        {
            if (Request.Cookies["login"] == null)
            {
                return RedirectToPage("Create");
            }
            return Page();
        }
        public IActionResult OnPost()
        {
            return RedirectToPage("Logout");
        }
    }
}