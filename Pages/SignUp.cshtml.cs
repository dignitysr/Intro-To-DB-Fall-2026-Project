using Checkpoint_19_Database.Database;
using Checkpoint_19_Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static Checkpoint_19_Database.Models.DEFS;

namespace Checkpoint_19_Database.Pages
{
    public class SignUpModel : PageModel
    {
        [BindProperty]
        public string username { get; set; } = "";
        [BindProperty]
        public string password { get; set; } = "";
        public string statusString = "";
        public string errorMessage { get; set; } = "";
        public DBController dbController;

        public SignUpModel(IConfiguration _config)
        {
            dbController = new DBController(_config);
        }
        public IActionResult OnPost()
        {
            bool successful = dbController.SignUp(username, password);
            if (successful)
            {
                HttpContext.Session.SetInt32("accessLevel", 0);
                HttpContext.Session.SetString("username", username);
                return RedirectToPage("/Citizens");
            }
            else
            {
                errorMessage = "Failed to sign up! Does this account already exist?";
            }
            return Page();
        }
    }
}
