using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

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
