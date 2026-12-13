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
        [BindProperty] public string Staff_ID   { get; set; }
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
        public void OnGet()
        {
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
           dbController.InductInmate(Inmate_ID, SSID, First_Name, Middle_Initial, Last_Name, Crime, Admission_Date, Release_Date, Cell);
            Console.WriteLine(Cell);
        }
        public void OnPostGetInmate()
        {
           SelectedInmate= dbController.GetInmate(SelectedInmateId);
        }
        public void OnPostRemoveInmate()
        {
            dbController.RemoveInmate(SelectedInmateId);
        }
        public void OnPostInductGuard()
        {
            dbController.InductGuard(Staff_ID, SSID_G, First_Name_G, Middle_Initial_G, Last_Name_G, Wage, Assigned_Cell);
            Console.WriteLine(Assigned_Cell);
        }
        public void OnPostShowGuard()
        {
            SelectedGuard = dbController.ShowGuard(SelectedGuardId);
        }
        public void OnPostRemoveGuard()
        {
           dbController.RemoveGuard(SelectedGuardId);
        }
        public void OnPostUpdateStaffWage()

        {
            if (new_Wage <= 0)
            {
                ModelState.AddModelError("new_Wage", "Wage must be greater than 0.");
            }
            dbController.UpdateStaffWage(SelectedstaffId, new_Wage);
        }
    }
}
