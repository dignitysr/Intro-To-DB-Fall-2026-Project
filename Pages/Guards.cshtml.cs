using Checkpoint_19_Database.Database;
using Checkpoint_19_Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace Checkpoint_19_Database.Pages
{
    public class GuardsModel : PageModel
    {   
        
        public DBController dbController;
        public List<Inmate> inmates { get; set; } = [];
        [BindProperty]public string ErrorMessage {  get; set; }
        [BindProperty] public string SelectedInmateId { get; set; }
        [BindProperty] public string SelectedInmateIDIncident { get; set; }
        [BindProperty] public int IncidentID { get; set; }
        [BindProperty] public string IncidentDate { get; set; }
        [BindProperty] public string IncidentDescription { get; set; }
        [BindProperty] public string GuardIDHC { get; set; }
        [BindProperty] public string DateHC { get; set; }
        [BindProperty] public int CountHC { get; set; }
        public Inmate SelectedInmate { get; set; }
        public List<string> crimes { get; set; } = [];
        public List<DisciplinaryIncident> incidents { get; set; } = [];
        public List<HeadcountLog> logs { get; set; } = [];
        public List<Guard> guards { get; set; } = [];

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("accessLevel") != (int)DEFS.AccessLevel.GUARD)
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }

        public GuardsModel(IConfiguration _config)
        {
            dbController = new DBController(_config);
            DataTable inmatesList = dbController.GetAllInmates();
            foreach (DataRow inmateRow in inmatesList.Rows)
            {
                Inmate inmate = DEFS.ConvertInmateRowToObject(inmateRow);
                inmates.Add(inmate);
            }
            DataTable guardList = dbController.GetallGuards();
            foreach (DataRow guardRow in guardList.Rows)
            {
                Guard guard = DEFS.ConvertGuardRowToObject(guardRow);
                guards.Add(guard);
            }
            DataTable logsList = dbController.GetHeadcountLogs();
            foreach (DataRow logRow in logsList.Rows)
            {
                HeadcountLog log = DEFS.ConvertHeadcountLogRowToObject(logRow);
                logs.Add(log);
            }
        }

        public string GetCellFormatted(int cellID)
        {
            Cell cell = dbController.GetCell(SelectedInmate.cellNumber);
            if (cell == null) return "N/A";
            return DEFS.GetFormattedCellString(cell);
        }
        public void OnPostViewInmate()
        {
            SelectedInmate = dbController.GetInmate(SelectedInmateId);
            if(SelectedInmate == null) 
            {
                ErrorMessage = "No inmate Found";
                return;
            }
            DataTable crimesTable = dbController.GetCrime(SelectedInmateId);
            foreach (DataRow crime in crimesTable.Rows)
            {
                crimes.Add(Convert.ToString(crime["Crime_discription"]));
            }
            DataTable incidentsTable = dbController.GetDisciplinaryIncidents(SelectedInmateId);
            foreach (DataRow incident in incidentsTable.Rows)
            {
                incidents.Add(DEFS.ConvertDisciplinaryIncidenRowToObject(incident));
            }
        }

        public void OnPostRecordIncident()
        {
            if (IncidentID <= 0)
            {
                ErrorMessage = "Enter valid Incident ID";
                return;
            }
            if(!dbController.RecordDisciplinaryIncident(IncidentID, SelectedInmateIDIncident, IncidentDescription, IncidentDate))
            {
                ErrorMessage = "Failed to record Disciplinary Incident";
                return;
            }
        }

        public void OnPostAddHeadcount()
        {
            if (CountHC < 0)
            {
                ErrorMessage = "Enter valid HeadCount";
                return;
            }
            dbController.AddHeadcountLog(GuardIDHC, CountHC, DateHC);
        }
    }
}
