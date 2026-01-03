using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookStoreMVC.Pages.Admin
{
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
            // Ki?m tra quy?n truy c?p admin
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                Response.Redirect("/Account/Info");
            }
        }
    }
}