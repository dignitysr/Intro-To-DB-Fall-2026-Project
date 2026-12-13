using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
namespace Checkpoint_19_Database.Models
{
    public class DisciplinaryIncident
    {
        [BindProperty]
        public int incidentId { get; set; }

        [BindProperty]
        public string incidentDescription { get; set; } = "";

        [BindProperty]
        public string date {  get; set; }
    }
}
