using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Checkpoint_19_Database.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnPostLogIn()
        {
            return RedirectToPage("/LogIn");
        }
        public IActionResult OnPostSignUp()
        {
            return RedirectToPage("/SignUp");
        }
    }
}
