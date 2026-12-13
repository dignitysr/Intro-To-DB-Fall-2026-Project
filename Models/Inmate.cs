using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
namespace Checkpoint_19_Database.Models
{
    public class Inmate
    {
        [BindProperty]
        public string inmateID { get; set; } = "";
        [BindProperty]
        public int SSID { get; set; }
        [BindProperty]
        public string firstName { get; set; } = "";
        [BindProperty]
        public string middleName { get; set; } = "";
        [BindProperty]
        public string lastName { get; set; } = "";
        [BindProperty]
        public string admissionDate { get; set; } = "";
        [BindProperty]
        public string releaseDate { get; set; } = "";
        [BindProperty]
        public int cellNumber { get; set; }
    }
}
