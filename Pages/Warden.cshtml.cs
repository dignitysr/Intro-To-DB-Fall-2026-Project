using Checkpoint_19_Database.Database;
using Checkpoint_19_Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel;
using System.Data;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Checkpoint_19_Database.Pages
{
    public class WardenModel : PageModel

    {
        [BindProperty] public string ErrorMessage { get; set; }
        [BindProperty] public string Inmate_ID { get; set; }
        [BindProperty] public int SSID { get; set; }
        [BindProperty] public string First_Name { get; set; }
        [BindProperty] public string Middle_Initial { get; set; }
        [BindProperty] public string Last_Name { get; set; }
        [BindProperty] public string Crime { get; set; }
        [BindProperty] public string Admission_Date { get; set; }
        [BindProperty] public string Release_Date { get; set; }
        [BindProperty] public int Cell { get; set; }
        public List<Cell> cells { get; set; } = [];
        public List<Inmate> inmates { get; set; } = [];
        [BindProperty] public string SelectedInmateId { get; set; }
        public Inmate SelectedInmate;
        public DBController dbController;
        [BindProperty] public int Staff_ID   { get; set; }
        [BindProperty] public int SSID_G { get; set; }
        [BindProperty] public string First_Name_G{ get; set; }
        [BindProperty] public string Middle_Initial_G { get; set; }
        [BindProperty] public string Last_Name_G { get; set; }
        [BindProperty] public double Wage { get; set; }
        [BindProperty] public int Assigned_Cell { get; set; }
        [BindProperty] public int SelectedGuardId { get; set; }
        public Guard SelectedGuard;
        public List<Guard> guards { get; set; } = [];
        [BindProperty] public double  new_Wage { get; set; }
        public List<Staff> staffs { get; set; } = [];
        public Staff Selectedstaff;
        [BindProperty] public int SelectedstaffId { get; set; }
        [BindProperty] public string accountName { get; set; }
        [BindProperty] public string accountAccess { get; set; }
        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("accessLevel") != (int)DEFS.AccessLevel.WARDEN)
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }
        public WardenModel(IConfiguration _config)
        {
            dbController = new DBController(_config);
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
            DataTable guardsList = dbController.GetallGuards();
            foreach (DataRow guardRow in guardsList.Rows)
            {
                Guard guard = DEFS.ConvertGuardRowToObject(guardRow);
                guards.Add(guard);
            }
            DataTable staffList = dbController.GetallStaff();
            foreach (DataRow staffRow in staffList.Rows)
            {
                Staff staff = DEFS.ConvertStaffRowToObject(staffRow);
                staffs.Add(staff);
            }
        }
        public void OnPostInductInmate()
        {
            if (string.IsNullOrWhiteSpace(First_Name) || !First_Name.All(char.IsLetter))
            {
                ErrorMessage = "First name must contain letters only.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Middle_Initial) || !Middle_Initial.All(char.IsLetter))
            {
                ErrorMessage = "First name must contain letters only.";
                return;
            }

            if (Cell <= 0)
            {
                ErrorMessage = "Please enter a valid cell number.";
                return;

            }
            if (SSID_G <= 0)
            {
                ErrorMessage = "Please enter a valid SSID_G number.";
                return;
            }

            if (!DateTime.TryParse(Admission_Date, out DateTime admission))
            {
                ErrorMessage = "Please enter a valid admission date.";
                return;
            }

            if (!DateTime.TryParse(Release_Date, out DateTime release))
            {
                ErrorMessage = "Please enter a valid release date.";
                return;
            }

            if (admission >= release)
            {
                ErrorMessage = "Admission date must be before the release date.";
                return;
            }
            if(!dbController.InductInmate(Inmate_ID, SSID, First_Name, Middle_Initial, Last_Name, Crime, Admission_Date, Release_Date, Cell))
            {
                ErrorMessage = "Couldn't induct inmate";
                return;
            }
            Console.WriteLine(Cell);
        }
        public void OnPostGetInmate()
        {
           SelectedInmate= dbController.GetInmate(SelectedInmateId);
            if (SelectedInmate == null)
            {
                ErrorMessage = "No guard found with that ID.";
                return;
            }
        }
        public void OnPostRemoveInmate()
        {
           if (!dbController.RemoveInmate(SelectedInmateId)){
                ErrorMessage = "Removing inmate failed";
                return;
            }
        }
        public void OnPostInductGuard()
        {
            if (string.IsNullOrWhiteSpace(Middle_Initial_G) || !First_Name_G.All(char.IsLetter))
            {
                ErrorMessage = "Middle Initial must contain letters only.";
                return;
            }
            if (string.IsNullOrWhiteSpace(First_Name_G) || !First_Name_G.All(char.IsLetter))
            {
                ErrorMessage = "First name must contain letters only.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Last_Name_G) || !First_Name_G.All(char.IsLetter))
            {
                ErrorMessage = "Las name must contain letters only.";
                return;
            }
            if (Staff_ID <= 0)
            {
                ErrorMessage = "Staff ID must be a positive number.";
                return;
            }
            if (SSID_G <= 0)
            {
                ErrorMessage = "Staff ID must be a positive number.";
                return;
            }

            if (Wage <= 0)
            {
                ErrorMessage = "Wage must be greater than 0.";
                return;
            }

            if (Assigned_Cell <= 0)
            {
                ErrorMessage = "Please enter a valid cell number.";
                return;
            }

            if (! dbController.InductGuard(Staff_ID, SSID_G, First_Name_G, Middle_Initial_G, Last_Name_G, Wage, Assigned_Cell))
            {
                ErrorMessage = "Couldn't induct guard";
                return;
            }
            Console.WriteLine(Assigned_Cell);
        }
        public void OnPostShowGuard()
        {
            if (SelectedGuardId <= 0)
            {
                ErrorMessage = "Please enter a valid Staff ID.";
                return;
            }
            SelectedGuard = dbController.ShowGuard(SelectedGuardId);
            if (SelectedGuard == null)
            {
                ErrorMessage = "No guard found with that ID.";
                return;
            }
        }
        public void OnPostRemoveGuard()

        {
            if (SelectedGuardId <= 0)
            {
                ErrorMessage = "Please enter a valid Staff ID.";
                return;
            }
            if (!dbController.RemoveGuard(SelectedGuardId))
            {
                ErrorMessage = "Removing guard failed";
                return;
            }
        }
        public void OnPostUpdateStaffWage()

        {
            if (SelectedGuardId <= 0)
            {
                ErrorMessage = "Please enter a valid staff ID.";
                return;
            }
            if (new_Wage <= 0)
            {
                ErrorMessage = "Wage must be greater than 0.";
                return; 
            }

            if(!dbController.UpdateStaffWage(SelectedstaffId, new_Wage))
            {
                ErrorMessage = "updating staff wage failed";
                return;
            }
        }

        public void OnPostUpdateAccess()
        {
            if (!dbController.UpdateAccessLevel(accountName, accountAccess)) ErrorMessage = "Invalid account name entered!";
        }

        public string GetCellFormatted(int cellID)
        {
            Cell cell = dbController.GetCell(cellID);
            if (cell == null) return "N/A";
            return DEFS.GetFormattedCellString(cell);
        }
    }
}
