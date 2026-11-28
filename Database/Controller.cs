using Checkpoint_19_Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using System.Security;

namespace Checkpoint_19_Database.Database
{
    public class DBController
    {

        DBManager dbMan;

        public DBController(IConfiguration config) {
            dbMan = new DBManager(config);
        }

        public DEFS.AccessLevel LogIn(string username, string password) {
            string query = "SELECT Access_level FROM Accounts WHERE User_name = '" + username + "' AND Password = '" + password + "';";
            string accessLevel = Convert.ToString(dbMan.ExecuteScalar(query));

            switch (accessLevel) {
                case "Citizen":
                    return DEFS.AccessLevel.CITIZEN;
                case "Guard":
                    return DEFS.AccessLevel.GUARD;
                case "Medical Staff":
                    return DEFS.AccessLevel.MEDICAL_STAFF;
                case "Administration":
                    return DEFS.AccessLevel.ADMINISTRATION;
                case "Warden":
                    return DEFS.AccessLevel.WARDEN;
                default:
                    return DEFS.AccessLevel.NONE;
            }

        }

        public DataTable GetAllInmates() {
            string query = "SELECT * FROM Inmates";
            return dbMan.ExecuteReader(query);
        }

    }
}
