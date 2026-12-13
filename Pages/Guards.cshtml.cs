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
        [BindProperty] public string SelectedInmateId { get; set; }

        public void OnGet()
        {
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
        }
        public void ViewInmateAndDispIncd()
        { 

        }
    }
}
