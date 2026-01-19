using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Cookie.Models;

namespace Cookie.Pages
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Login login { get; set; } = default!;

        public IActionResult OnGet()
        {
            return Page();
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                var option = new CookieOptions();
                option.Expires = DateTime.Now.AddDays(10);
                Response.Cookies.Append("login", login.UserName!, option);
                return RedirectToPage("Index");
            }
            return Page();
        }
    }
}