using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
namespace Checkpoint_19_Database.Models
{
    public class Citizen
    {
        [BindProperty]
        public int ssn { get; set; }
        [BindProperty]
        public string firstName{ get; set; } = "";
        [BindProperty]
        public string middleName { get; set; } = "";

        [BindProperty]
        public string lastName { get; set; }


    }
}
