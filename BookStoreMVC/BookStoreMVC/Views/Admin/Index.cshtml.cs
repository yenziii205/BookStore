using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BookStoreMVC.Models;
using System.Collections.Generic;
using System.Linq;

namespace BookStoreMVC.Views.Admin
{
    public class IndexModel : PageModel
    {

        public List<Book>? Books { get; set; }
        public string? SessionUsername { get; private set; }
        public string? SessionRole { get; private set; }
        public string? SessionFullName { get; private set; }
        public bool IsAdmin => string.Equals(SessionRole, "Admin", System.StringComparison.OrdinalIgnoreCase);

        public void OnGet()
        {
            // Read session values for diagnostics
            SessionUsername = HttpContext.Session.GetString("Username");
            SessionRole = HttpContext.Session.GetString("Role");
            SessionFullName = HttpContext.Session.GetString("FullName");

            // Load books only if admin (safe demo)
            if (IsAdmin)
            {
                // Replace by DB load in production
                Books = new List<Book>(); // demo empty list
            }
            else
            {
                Books = new List<Book>();
            }
        }
    }
}