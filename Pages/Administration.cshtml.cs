using Checkpoint_19_Database.Database;
using Checkpoint_19_Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace Checkpoint_19_Database.Pages
{
    public class AdministrationcshtmlModel : PageModel
    {

        public DBController dbController;
        public List<Inmate> inmates { get; set; } = [];
        [BindProperty] public string SelectedInmateId { get; set; }
        public List<Cell> cells { get; set; } = [];
        [BindProperty] public int Cell { get; set; }
        public List<CitizenRequest> citizenRequests = [];
        [BindProperty] public string StatusFilter { get; set; } = "All Requests";
        public bool reportGenerated { get; set; } = false;
        public int totalInmates { get; set; }
        public int totalStaff { get; set; }
        public int totalIncidents { get; set; }
        public double avgStaffWage { get; set; }
        public DataTable behaviorReport { get; set; } = new DataTable();
        public DataTable cellReport { get; set; } = new DataTable();
        public DataTable requestReport { get; set; } = new DataTable();
        public DataTable bloodTypeReport { get; set; } = new DataTable();
        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("accessLevel") != (int)DEFS.AccessLevel.ADMINISTRATION)
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }

        public AdministrationcshtmlModel(IConfiguration _config)
        {
            dbController = new DBController(_config);
            DataTable citizenRequestList = dbController.GetCitizenRequests("All Requests");
            foreach (DataRow citizenRequestRow in citizenRequestList.Rows)
            {
                CitizenRequest citizenRequest = DEFS.ConvertCitizenRequestRowToObject(citizenRequestRow);
                citizenRequests.Add(citizenRequest);
            }
            DataTable CellList = dbController.Getallcells();
            foreach (DataRow cellRow in CellList.Rows)
            {
                Cell cell = DEFS.ConvertCellRowToObject(cellRow);
                cells.Add(cell);
            }
            DataTable inmatesList = dbController.GetAllInmates();
            foreach (DataRow inmateRow in inmatesList.Rows)
            {
                Inmate inmate = DEFS.ConvertInmateRowToObject(inmateRow);
                inmates.Add(inmate);
            }
        }

        public void OnPostApprove(int requestID)
        {
            dbController.UpdateRequestStatus(requestID, "Approved");
        }
        public void OnPostDeny(int requestID)
        {
            dbController.UpdateRequestStatus(requestID, "Denied");
        }
        public void OnPostMoveInmate()
        {
            dbController.MoveInmate(SelectedInmateId, Cell);
        }
        public void OnPostGetCitizenRequests()
        {
            citizenRequests.Clear();
            DataTable citizenRequestList;

            if (string.IsNullOrEmpty(StatusFilter) || StatusFilter == "All" || StatusFilter == "All Requests")
            {
                citizenRequestList = dbController.GetCitizenRequests("All Requests");
            }
            else
            {
                citizenRequestList = dbController.GetCitizenRequests(StatusFilter);
            }

            foreach (DataRow citizenRequestRow in citizenRequestList.Rows)
            {
                CitizenRequest citizenRequest = DEFS.ConvertCitizenRequestRowToObject(citizenRequestRow);
                citizenRequests.Add(citizenRequest);
            }
        }
        public void OnPostGenerateReports()
        {
            reportGenerated = true;

            // Managerial stats
            totalInmates = dbController.GetTotalInmatesCount();
            totalStaff = dbController.GetTotalStaffCount();
            totalIncidents = dbController.GetTotalIncidentsCount();
            avgStaffWage = dbController.GetAverageStaffWage();

            // Detailed stats
            behaviorReport = dbController.GetInmateBehaviorReport();
            cellReport = dbController.GetCellOccupancyReport();
            requestReport = dbController.GetRequestStatusReport();
            bloodTypeReport = dbController.GetBloodTypeReport();
        }
    }
}
