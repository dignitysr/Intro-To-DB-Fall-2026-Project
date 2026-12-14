using Checkpoint_19_Database.Database;
using Checkpoint_19_Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace Checkpoint_19_Database.Pages
{
    public class CitizensModel : PageModel
    {
        [BindProperty] public string ErrorMessage {  get; set; }
        public List<Inmate> inmates { get; set; } = [];
        public List<string> crimes { get; set; } = [];
        public DBController dbController;
        [BindProperty] public string SelectedInmateId { get; set; }
        [BindProperty] public int citizenSSN { get; set; }
        [BindProperty] public string citizenFirstName { get; set; }
        [BindProperty] public string citizenMiddleName { get; set; }
        [BindProperty] public string citizenLastName { get; set; }
        [BindProperty] public string selectedInmateVisit { get; set; }
        [BindProperty] public string visitDate { get; set; }
        [BindProperty] public string visitDetails { get; set; }
        [BindProperty] public string selectedInmatePackage { get; set; }
        [BindProperty] public string deliveryType { get; set; }
        [BindProperty] public string packageContent { get; set; }
        [BindProperty] public int requestTrackID { get; set; }
        [BindProperty] public int latestRequestID { get; set; } = 0;
        public Inmate SelectedInmate { get; set; }
        public PackageStatus selectedPackageStatus { get; set; }
        public CitizensModel(IConfiguration _config)
        {
            dbController = new DBController(_config);
            DataTable inmatesList = dbController.GetAllInmates();
            foreach (DataRow inmateRow in inmatesList.Rows)
            {
                Inmate inmate = DEFS.ConvertInmateRowToObject(inmateRow);
                inmates.Add(inmate);
            }
        }
        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("accessLevel") != (int)DEFS.AccessLevel.CITIZEN)
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }

        public void OnPostSearchInmate()
        {
            SelectedInmate = dbController.GetInmate(SelectedInmateId);
            DataTable crimesTable = dbController.GetCrime(SelectedInmateId);
            foreach(DataRow crime in crimesTable.Rows)
            {
                crimes.Add(Convert.ToString(crime["Crime_discription"]));
            }
        }

        public string GetCellFormatted(int cellID)
        {
            Cell cell = dbController.GetCell(cellID);
            if (cell == null) return "N/A";
            return DEFS.GetFormattedCellString(cell);
        }

        public void OnPostAddVisit()
        {
            if (citizenSSN <= 0)
            {
                ErrorMessage = "Enter a valid citizenSSN";
                return;
            }

            if (!dbController.CitizenExists(citizenSSN))
            {
                if (string.IsNullOrWhiteSpace(citizenFirstName) || !citizenFirstName.All(char.IsLetter))
                {
                    ErrorMessage = "First name must contain letters only.";
                    return;
                }

                if (!string.IsNullOrEmpty(citizenMiddleName) && !citizenMiddleName.All(char.IsLetter))
                {
                    ErrorMessage = "Middle name must contain letters only.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(citizenLastName) || !citizenLastName.All(char.IsLetter))
                {
                    ErrorMessage = "Last name must contain letters only.";
                    return;
                }
            }

            if(!dbController.InsertRequest(citizenSSN, citizenFirstName, citizenMiddleName, citizenLastName, selectedInmateVisit, visitDate, visitDetails))
            {
                ErrorMessage = "Couldn't Insert request";
                return;
            }

            latestRequestID = dbController.GetMostRecentRequest();
        }

        public void OnPostSendPackage()
        {
            if (citizenSSN <= 0)
            {
                ErrorMessage = "Enter a valid citizenSSN";
                return;
            }

            if (!dbController.CitizenExists(citizenSSN))
            {
                if (string.IsNullOrWhiteSpace(citizenFirstName) || !citizenFirstName.All(char.IsLetter))
                {
                    ErrorMessage = "First name must contain letters only.";
                    return;
                }

                if (!string.IsNullOrEmpty(citizenMiddleName) && !citizenMiddleName.All(char.IsLetter))
                {
                    ErrorMessage = "Middle name must contain letters only.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(citizenLastName) || !citizenLastName.All(char.IsLetter))
                {
                    ErrorMessage = "Last name must contain letters only.";
                    return;
                }
            }
            if (deliveryType != "Funds" && deliveryType != "Package")
            {
                ErrorMessage = "Enter a valid delivery type";
                return;
            }
            if(!dbController.InsertPackageRequest(citizenSSN, citizenFirstName, citizenMiddleName, citizenLastName, selectedInmatePackage, deliveryType, packageContent))
            {
                ErrorMessage = "Couldn't Insert package request";
                return;
            }

            latestRequestID = dbController.GetMostRecentRequest();
        }

        public void OnPostTrackRequest()
        {
            if (citizenSSN <= 0) {
                ErrorMessage = "Enter a valid citizenSSN";
                return;
            }
            if (requestTrackID <= 0) {
                ErrorMessage = "enter a valid request Track ID";
                return;
            }

            selectedPackageStatus = dbController.TrackPackageStatus(citizenSSN, requestTrackID);
            if (selectedPackageStatus == null) {
                ErrorMessage = "no package with these parameters ";
                return;
                }
        }
    }
}
