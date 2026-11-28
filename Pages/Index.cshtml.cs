using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Checkpoint_19_Database.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnPostTut1()
        {
            return RedirectToPage("/TestPage");
        }
        public IActionResult OnPostLogIn()
        {
            return RedirectToPage("/LogIn");
        }
        public IActionResult OnPostMedicalStaff()
        {
            return RedirectToPage("/MedicalStaff");
        }
        public IActionResult OnPostAdmin()
        {
            return RedirectToPage("/Administration");
        }
    }
}
