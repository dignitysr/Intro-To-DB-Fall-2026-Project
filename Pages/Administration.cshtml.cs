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
        public List<CitizenRequest> citizenRequests = [];
        public void OnGet()
        {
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
        }

        public void OnPostApprove(int requestID)
        {
            dbController.UpdateRequestStatus(requestID, "Approved");
        }
    }
}
