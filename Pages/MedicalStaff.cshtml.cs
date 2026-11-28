using Checkpoint_19_Database.Database;
using Checkpoint_19_Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace Checkpoint_19_Database.Pages
{
    public class MedicalStaffModel : PageModel
    {
        [BindProperty]
        public MedicalLog medicalLog { get; set; }
        [BindProperty]
        public Inmate associatedInmate { get; set; }
        public DBController dbController;
        public List<Inmate> inmates { get; set; } = [];

        public MedicalStaffModel(IConfiguration _config) {
            dbController = new DBController(_config);
            DataTable inmatesList = dbController.GetAllInmates();
            foreach(DataRow inmateRow in inmatesList.Rows) {
                Inmate inmate = DEFS.ConvertInmateRowToObject(inmateRow);
                inmates.Add(inmate);
            }
        }
        public void OnGet()
        {

        }
    }
}
