using Microsoft.AspNetCore.Mvc;

namespace Checkpoint_19_Database.Models
{
    public class CitizenRequest
    {
        [BindProperty]
        public int requestID { get; set; }
        [BindProperty]
        public string status { get; set; } = "";
        [BindProperty]
        public string requestDetails { get; set; } = "";
        [BindProperty]
        public int citizenSSN { get; set; }
    }
}
