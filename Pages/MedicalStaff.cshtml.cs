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
        public Inmate associatedInmate { get; set; } = null;
        [BindProperty]
        public string associatedInmateID { get; set; }
        [BindProperty]
        public string newAllergyName { get; set; }
        [BindProperty]
        public string newSurgeryName { get; set; }
        [BindProperty]
        public string newIllnessName { get; set; }
        public bool hasNoLog = false;
        public DBController dbController;
        public List<Inmate> inmates { get; set; } = [];

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("accessLevel") != (int)DEFS.AccessLevel.MEDICAL_STAFF)
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }
        public MedicalStaffModel(IConfiguration _config) {
            dbController = new DBController(_config);
            DataTable inmatesList = dbController.GetAllInmates();
            foreach(DataRow inmateRow in inmatesList.Rows) {
                Inmate inmate = DEFS.ConvertInmateRowToObject(inmateRow);
                inmates.Add(inmate);
            }
        }
        public void OnPostFetchLog()
        {
            associatedInmate = dbController.GetInmate(associatedInmateID);
            medicalLog = dbController.GetMedicalLog(associatedInmateID);
            if (medicalLog == null) {
                medicalLog = new MedicalLog();
                medicalLog.inmateID = associatedInmateID;
                medicalLog.bloodType = "O";
                hasNoLog = true;
            }
        }
        public void OnPostRemoveAllergy(string allergy) {
            associatedInmate = dbController.GetInmate(associatedInmateID);
            medicalLog.allergies.Remove(allergy);
        }
        public void OnPostRemoveSurgery(string surgery) {
            associatedInmate = dbController.GetInmate(associatedInmateID);
            medicalLog.surgicalHistory.Remove(surgery);
        }
        public void OnPostRemoveIllness(string illness) {
            associatedInmate = dbController.GetInmate(associatedInmateID);
            medicalLog.chronicIllnesses.Remove(illness);
        }
        public void OnPostAddAllergy() {
            associatedInmate = dbController.GetInmate(associatedInmateID);
            if (newAllergyName != null) medicalLog.allergies.Add(newAllergyName);
        }
        public void OnPostAddSurgery() {
            associatedInmate = dbController.GetInmate(associatedInmateID);
            if (newSurgeryName != null)  medicalLog.surgicalHistory.Add(newSurgeryName);
        }
        public void OnPostAddIllness() {
            associatedInmate = dbController.GetInmate(associatedInmateID);
            if (newIllnessName != null) medicalLog.chronicIllnesses.Add(newIllnessName);
        }
        public void OnPostSubmitChanges() {
            associatedInmate = dbController.GetInmate(associatedInmateID);
            dbController.UpdateMedicalLog(medicalLog);
        }
    }
}
