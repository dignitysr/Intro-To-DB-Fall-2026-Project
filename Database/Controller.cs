using Checkpoint_19_Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Checkpoint_19_Database.Database
{
    public class DBController
    {

        DBManager dbMan;

        public DBController(IConfiguration config) {
            dbMan = new DBManager(config);
        }

        public AccessLevel LogIn(string username, string password) {
            string query = "SELECT Access_level FROM Accounts WHERE User_name = '" + username + "' AND Password = '" + password + "';";
            string accessLevel = Convert.ToString(dbMan.ExecuteScalar(query));

            switch (accessLevel) {
                case "Citizen":
                    return AccessLevel.CITIZEN;
                case "Guard":
                    return AccessLevel.GUARD;
                case "Medical Staff":
                    return AccessLevel.MEDICAL_STAFF;
                case "Administration":
                    return AccessLevel.ADMINISTRATION;
                case "Warden":
                    return AccessLevel.WARDEN;
                default:
                    return AccessLevel.NONE;
            }

        }

    }
}
