using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
namespace Checkpoint_19_Database.Models
{
    public class Staff
    {
        [BindProperty]
        public int id { get; set; }

        [BindProperty]

        public int ssn { get; set; }

        [BindProperty]
        public string firstName { get; set; } = "";

        [BindProperty]
        public string middleName { get; set; } = "";

        [BindProperty]
        public string lastName { get; set; } = "";

        [BindProperty]

        public double wage { get; set; }
    }

   }
