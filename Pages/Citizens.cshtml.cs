using Checkpoint_19_Database.Database;
using Checkpoint_19_Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace Checkpoint_19_Database.Pages
{
    public class CitizensModel : PageModel
    {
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
        public void OnGet()
        {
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
            Cell cell = dbController.GetCell(SelectedInmate.cellNumber);
            if (cell == null) return "N/A";
            return DEFS.GetFormattedCellString(cell);
        }

        public void OnPostAddVisit()
        {
            dbController.InsertRequest(citizenSSN, citizenFirstName, citizenMiddleName, citizenLastName, selectedInmateVisit, visitDate, visitDetails);
        }

        public void OnPostSendPackage()
        {
            dbController.InsertPackageRequest(citizenSSN, selectedInmatePackage, deliveryType, packageContent);
        }

        public void OnPostTrackRequest()
        {
            selectedPackageStatus = dbController.TrackPackageStatus(citizenSSN, requestTrackID);
        }
    }
}
