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
        public void OnPost()
        {
            DEFS.AccessLevel accessLevel = controller.LogIn(username, password);
            if (accessLevel == DEFS.AccessLevel.NONE) statusString = "No account exists matching these parameters.";
            else
            {
                HttpContext.Session.SetInt32("accessLevel", (int)accessLevel);
                statusString = "Log In successful!";
            }
        }
    }
}
