using Microsoft.AspNetCore.Mvc;

namespace Checkpoint_19_Database.Models
{
    public class MedicalLog
    {
        [BindProperty]
        public string inmateID { get; set; } = "";
        [BindProperty]
        public string bloodType { get; set; } = "";
        [BindProperty]
        public List<string> allergies { get; set; } = [];
        [BindProperty]
        public List<string> chronicIllnesses { get; set; } = [];
        [BindProperty]
        public List<string> surgicalHistory { get; set; } = [];
    }
}
