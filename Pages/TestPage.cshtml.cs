using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Checkpoint_19_Database.Models;

namespace Checkpoint_19_Database.Pages
{
    public class TestPageModel : PageModel
    {
        
        public IActionResult OnPost()
        {
            return RedirectToPage("/CSharpStuffs");
        }
    }
}
