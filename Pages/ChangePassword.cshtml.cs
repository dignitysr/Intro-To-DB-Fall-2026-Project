using Checkpoint_19_Database.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Checkpoint_19_Database.Pages
{
    public class ChangePasswordModel : PageModel
    {
        [BindProperty]
        public string username { get; set; } = "";
        [BindProperty]
        public string oldPassword { get; set; } = "";
        [BindProperty]
        public string newPassword { get; set; } = "";
        public string statusString = "";
        public string errorMessage { get; set; } = "";
        public DBController dbController;

        public ChangePasswordModel(IConfiguration _config)
        {
            dbController = new DBController(_config);
        }
        public IActionResult OnPost()
        {
            bool successful = dbController.ChangePassword(username, oldPassword, newPassword);
            if (successful)
            {
                return RedirectToPage("/LogIn");
            }
            else
            {
                errorMessage = "Failed to Change password! Did old password not match?";
            }
            return Page();
        }
    }
}
