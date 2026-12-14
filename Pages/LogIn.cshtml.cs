using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Checkpoint_19_Database.Models;
using Checkpoint_19_Database.Database;

namespace Checkpoint_19_Database.Pages
{
    public class LogInModel : PageModel
    {
        [BindProperty]
        public string username { get; set; } = "";
        [BindProperty]
        public string password { get; set; } = "";
        public string statusString = "";
        public DBController controller;

        public LogInModel(IConfiguration _config) {
            controller = new DBController(_config);
        }
        public IActionResult OnGetLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Login");
        }
        public IActionResult OnPost()
        {
            DEFS.AccessLevel accessLevel = controller.LogIn(username, password);
            if (accessLevel == DEFS.AccessLevel.NONE) { statusString = "No account exists matching these parameters."; return RedirectToPage("/LogIn"); }
            else
            {
                HttpContext.Session.SetInt32("accessLevel", (int)accessLevel);
                HttpContext.Session.SetString("username", username);
                statusString = "Log In successful!";
            }

            switch (HttpContext.Session.GetInt32("accessLevel"))
            {
                case (int)DEFS.AccessLevel.ADMINISTRATION:
                    return RedirectToPage("/Administration");
                case (int)DEFS.AccessLevel.WARDEN:
                    return RedirectToPage("/Warden");
                case (int)DEFS.AccessLevel.MEDICAL_STAFF:
                    return RedirectToPage("/MedicalStaff");
                case (int)DEFS.AccessLevel.GUARD:
                    return RedirectToPage("/Guards");
                case (int)DEFS.AccessLevel.CITIZEN:
                    return RedirectToPage("/Citizens");
            }

            return RedirectToPage("/LogIn");
        }
    }
}
