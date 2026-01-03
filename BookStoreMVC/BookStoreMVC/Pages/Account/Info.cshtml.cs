using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookStoreMVC.Pages.Account
{
    public class InfoModel : PageModel
    {
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string? Role { get; set; }

        public void OnGet()
        {
            Username = HttpContext.Session.GetString("Username");
            FullName = HttpContext.Session.GetString("FullName");
            Role = HttpContext.Session.GetString("Role");
        }
    }
}