using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
namespace Checkpoint_19_Database.Models
{
    public class Guard:Staff
    {
       [BindProperty]

       public int assignedCell {  get; set; }
    }
}
