using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Checkpoint_19_Database.Pages
{
    public class CSharpStuffsModel : PageModel
    {
        [BindProperty]
        public string username { get; set; } = "";
        [BindProperty] 
        public string password { get; set; } = "";
        public string statusString = ""; 
        
        public void OnPost()
        {

            if (username == "admin" && password == "admin") statusString = "Successful Login!";
            else statusString = "Failed Login!";

        }
    }
}
