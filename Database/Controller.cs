using Checkpoint_19_Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Specialized;
using System.Data;
using System.Security;
using Microsoft.AspNetCore.Identity;

namespace Checkpoint_19_Database.Database
{
    public class DBController
    {

        DBManager dbMan;
        PasswordHasher<object> hasher = new PasswordHasher<object>();

        public DBController(IConfiguration config) {
            dbMan = new DBManager(config);
        }

        public DEFS.AccessLevel LogIn(string username, string password)
        {
            string user = username.Replace("'", "''");

            string query = "SELECT Password FROM Accounts WHERE User_name = '" + user + "';";
            string storedHash = Convert.ToString(dbMan.ExecuteScalar(query));
            if (string.IsNullOrEmpty(storedHash))
                return DEFS.AccessLevel.NONE;

            var result = hasher.VerifyHashedPassword(null, storedHash, password);
            if (result == PasswordVerificationResult.Failed)
                return DEFS.AccessLevel.NONE;

            query = "SELECT Access_level FROM Accounts WHERE User_name = '" + user + "';";
            string accessLevel = Convert.ToString(dbMan.ExecuteScalar(query));

            switch (accessLevel)
            {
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

        public bool SignUp(string username, string password)
        {
            string user = username.Replace("'", "''");
            string query = "INSERT INTO Accounts VALUES ('" + user + "', '" + hasher.HashPassword(null, password) + "', 'Citizen');";
            return dbMan.ExecuteNonQuery(query) > 0;
        }

        public bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            string user = username.Replace("'", "''");
            string query = "SELECT Password FROM Accounts WHERE User_name = '" + user + "';";
            string storedHash = Convert.ToString(dbMan.ExecuteScalar(query));
            if (string.IsNullOrEmpty(storedHash))
                return false;

            var result = hasher.VerifyHashedPassword(null, storedHash, oldPassword);
            if (result == PasswordVerificationResult.Success ||
                result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                query = "UPDATE Accounts SET Password = '" + hasher.HashPassword(null, newPassword) + "' WHERE User_name = '" + user + "';";
                return dbMan.ExecuteNonQuery(query) > 0;
            }
            return false;
        }

        public DataTable GetAllInmates() {
            string query = "SELECT * FROM Inmates";
            return dbMan.ExecuteReader(query);
        }

        public Inmate GetInmate(string inmateID) {
            string query = "SELECT * FROM Inmates WHERE ID = '" + inmateID + "';";
            DataTable inmateResult = dbMan.ExecuteReader(query);
            if (inmateResult.Rows.Count == 0) return null;
            return DEFS.ConvertInmateRowToObject(dbMan.ExecuteReader(query).Rows[0]);
        }

        public MedicalLog GetMedicalLog(string inmateID) {
            string query = "SELECT Blood_Type FROM MedicalLog WHERE Inmate_ID = '" + inmateID + "';";
            DataTable bloodTypeResult = dbMan.ExecuteReader(query);
            if (bloodTypeResult.Rows.Count == 0) return null;
            DataRow bloodTypeRow = dbMan.ExecuteReader(query).Rows[0];
            query = "SELECT Allergy FROM Allergies WHERE Inmate_ID = '" + inmateID + "';";
            DataTable allergies = dbMan.ExecuteReader(query);
            query = "SELECT Surgical_History FROM SurgicalHistory WHERE Inmate_ID = '" + inmateID + "';";
            DataTable surgeries = dbMan.ExecuteReader(query);
            query = "SELECT Chronic_Illness FROM ChronicIllnesses WHERE Inmate_ID = '" + inmateID + "';";
            DataTable illnesses = dbMan.ExecuteReader(query);
            return DEFS.ConvertMedicalLogResultToObject(inmateID, bloodTypeRow, allergies, surgeries, illnesses);
        }

        public void UpdateMedicalLog(MedicalLog medicalLog)
        {
            Console.WriteLine(medicalLog.inmateID);
            string query = "SELECT COUNT(*) FROM MedicalLog WHERE Inmate_ID = '" + medicalLog.inmateID + "';";
            switch (dbMan.ExecuteScalar(query)) {
                case 0:
                    query = "INSERT INTO MedicalLog VALUES ('" + medicalLog.inmateID + "', '" + medicalLog.bloodType + "');";
                    break;
                default:
                    query = "UPDATE MedicalLog SET Blood_Type = '" + medicalLog.bloodType + "' WHERE Inmate_ID = '" + medicalLog.inmateID + "';";
                    break;
            }
            dbMan.ExecuteNonQuery(query);

            query = "DELETE FROM Allergies WHERE Inmate_ID = '" + medicalLog.inmateID + "';";
            dbMan.ExecuteNonQuery(query);

            foreach (string allergy in medicalLog.allergies)
            {
                query = "INSERT INTO Allergies VALUES ('" + medicalLog.inmateID + "', '" + allergy + "');";
                dbMan.ExecuteNonQuery(query);
            }

            query = "DELETE FROM SurgicalHistory WHERE Inmate_ID = '" + medicalLog.inmateID + "';";
            dbMan.ExecuteNonQuery(query);

            foreach (string surgery in medicalLog.surgicalHistory)
            {
                query = "INSERT INTO SurgicalHistory VALUES ('" + medicalLog.inmateID + "', '" + surgery + "');";
                dbMan.ExecuteNonQuery(query);
            }

            query = "DELETE FROM ChronicIllnesses WHERE Inmate_ID = '" + medicalLog.inmateID + "';";
            dbMan.ExecuteNonQuery(query);

            foreach (string illness in medicalLog.chronicIllnesses)
            {
                query = "INSERT INTO ChronicIllnesses VALUES ('" + medicalLog.inmateID + "', '" + illness + "');";
                dbMan.ExecuteNonQuery(query);
            }
        }


        // here

        public DataTable GetCitizenRequests(string statusFilter) // used in admianstration
        {
            string query;
            if (statusFilter == "All Requests")
            {
                query = "SELECT * FROM CitizenRequests;";
            }
            else
            {
                query = "SELECT * FROM CitizenRequests WHERE Status = '" + statusFilter + "';";
            }

            return dbMan.ExecuteReader(query);
        }

        public int UpdateRequestStatus(int requestID, string decision)  // upadte status used in adminstartion
        {
            string query = "UPDATE CitizenRequests SET Status = '" + decision + "' WHERE Request_ID = " + requestID + ";";
            Console.WriteLine(requestID);
            return dbMan.ExecuteNonQuery(query);
        }

        public bool InductInmate(string Inmate_ID, int SSID, string First_Name, string Middle_Initial, string Last_Name, string Crime, string Admission_Date, string Release_Date, int Cell) // insert inmate
        {
            string query = "INSERT INTO Inmates (ID, SSID, First_name, Middle_name, Last_name, Admission_date, Release_date, Cell_Number) VALUES ('" + Inmate_ID + "', " + SSID + ", '" + First_Name + "', '" + Middle_Initial + "', '" + Last_Name + "', '" + Admission_Date + "', '" + Release_Date + "', " + Cell + ");";
            int result = dbMan.ExecuteNonQuery(query);

            if (result == 0)
            {
                return false;
            }

          
                string crimeQuery = "INSERT INTO Crime (InmateID, Crime_discription, Date) VALUES ('" + Inmate_ID + "', '" + Crime + "', '" + Admission_Date + "');";
                dbMan.ExecuteNonQuery(crimeQuery);
            
            return true;
        }
        public bool InductGuard(int Staff_ID, int SSID, string First_Name, string Middle_Initial, string Last_Name, double Wage, int Cell) // insert guard
        {
            string staffquery = "INSERT INTO Staff (ID, SSN, First_name, Middle_name, Last_name, Wage) VALUES ('" + Staff_ID + "', " + SSID + ", '" + First_Name + "', '" + Middle_Initial + "', '" + Last_Name + "', " + Wage + ");";
            int result = dbMan.ExecuteNonQuery(staffquery);

            if (result == 0)
            {
                return false;
            }

            string guardquery = "INSERT INTO Guard (ID, Cell_Number) VALUES ('" + Staff_ID + "', " + Cell + ");";
            dbMan.ExecuteNonQuery(guardquery);

            return true;
        }
        public bool InsertRequest(int Citizen_SSN, string First_Name, string Middle_Initial, string Last_Name, string Inmate_ID, string Visit_Date, string Request_Details) // insert request
        {
            string citizenQuery = "INSERT INTO Citizen (SSN, First_name, Middle_name, Last_name) VALUES (" + Citizen_SSN + ", '" + First_Name + "', '" + Middle_Initial + "', '" + Last_Name + "');";
            dbMan.ExecuteNonQuery(citizenQuery);

            string query = "INSERT INTO CitizenRequests (Status, Request_detials, Citizen_SSN) VALUES ('Pending', '" + Request_Details + " - " + Visit_Date + "', " + Citizen_SSN + ");";
            int result = dbMan.ExecuteNonQuery(query);

            if (result == 0)
            {
                return false;
            }

           
                string addquery = "INSERT INTO Request_to (Request_ID, ID) VALUES (IDENT_CURRENT('CitizenRequests'), '" + Inmate_ID + "');";
                dbMan.ExecuteNonQuery(addquery);
            // we didn't use ident current in our course ,but it gets the last add id so we dont have to make a select query to get it than using it in the addquery
            

            return true;
        }



        public DataTable Getallcells() //gets all cells
        {
            string query = "SELECT * FROM Cell;";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetallGuards() // gets all guards
        {
            string query = "SELECT * FROM Staff, Guard WHERE Staff.ID = Guard.ID;";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetallStaff()// gets all guards
        {
            string query = "SELECT * FROM Staff;";
            return dbMan.ExecuteReader(query);
        }




        public bool RemoveInmate(string inmateID) //removes inamte in warden form
        {
            string query = "DELETE FROM Inmates WHERE ID = '" + inmateID + "';";
            int result = dbMan.ExecuteNonQuery(query);
            return result > 0;
        }
        public bool RemoveGuard(int staffID) // removes guard in warder form
        {
            dbMan.ExecuteNonQuery("DELETE FROM Guard WHERE ID = '" + staffID + "';");
            string query = "DELETE FROM Staff WHERE ID = '" + staffID + "';";
            int result = dbMan.ExecuteNonQuery(query);
            return result > 0;
        }



     
        public Guard ShowGuard(int guardID) // used in warden
        {
            string query = "SELECT * FROM Staff, Guard WHERE Staff.ID = Guard.ID AND Staff.ID = '" + guardID + "';";
            DataTable guardResult = dbMan.ExecuteReader(query);
            if (guardResult.Rows.Count == 0) return null;
            return DEFS.ConvertGuardRowToObject(guardResult.Rows[0]);
        }
        public bool UpdateStaffWage(int staffID, double newWage) // update wages useed in warder form
        {
            string query = "UPDATE Staff SET Wage = " + newWage + " WHERE ID = '" + staffID + "';";
            int result = dbMan.ExecuteNonQuery(query);
            return result > 0;
        }
        public Staff ShowStaff(int staffID) // used in wardan
        {
            string query = "SELECT * FROM Staff WHERE ID = '" + staffID + "';";
            DataTable staffResult = dbMan.ExecuteReader(query);
            if (staffResult.Rows.Count == 0) return null;
            return DEFS.ConvertStaffRowToObject(staffResult.Rows[0]);
        }
       
       public DataTable GetStatuses()
        {
            string query = "SELECT DISTINCT Status FROM CitizenRequests;";
            return dbMan.ExecuteReader(query);
        }
        public bool InsertPackageRequest(int Citizen_SSN, string First_Name, string Middle_Initial, string Last_Name, string Inmate_ID, string Delivery_Type, string Package_Contents) // insert package or funds request
        {
            string citizenQuery = "INSERT INTO Citizen (SSN, First_name, Middle_name, Last_name) VALUES (" + Citizen_SSN + ", '" + First_Name + "', '" + Middle_Initial + "', '" + Last_Name + "');";
            dbMan.ExecuteNonQuery(citizenQuery);
            string requestDetails = "Delivery Type: " + Delivery_Type + " | Package/Funds: " + Package_Contents + " | For Inmate: " + Inmate_ID;
            string query = "INSERT INTO CitizenRequests (Status, Request_detials, Citizen_SSN) VALUES ('Pending', '" + requestDetails + "', " + Citizen_SSN + ");";
            int result = dbMan.ExecuteNonQuery(query);
            string addquery = "INSERT INTO Request_to (Request_ID, ID) VALUES (IDENT_CURRENT('CitizenRequests'), '" + Inmate_ID + "');";
            dbMan.ExecuteNonQuery(addquery);
            if (result == 0)
            {
                return false;
            }
            return true;
        }
        public PackageStatus TrackPackageStatus(int citizenSSN, int requestID) // track by SSN and Request ID
        {
            string query = "SELECT CitizenRequests.*, Inmates.First_name, Inmates.Middle_name, Inmates.Last_name FROM CitizenRequests, Request_to, Inmates WHERE CitizenRequests.Request_ID = Request_to.Request_ID AND Request_to.ID = Inmates.ID AND CitizenRequests.Citizen_SSN = " + citizenSSN + " AND CitizenRequests.Request_ID = " + requestID + ";";
            DataTable result = dbMan.ExecuteReader(query);
            if (result == null || result.Rows.Count == 0) return null;
            return DEFS.ConvertPackageStatusRowToObject(result.Rows[0]);
        }
        public bool CitizenExists(int citizenSSN)
        {
            string query = "SELECT COUNT(*) FROM Citizen WHERE SSN = " + citizenSSN + ";";
            return Convert.ToInt32(dbMan.ExecuteScalar(query)) > 0;
        }
        public CitizenRequest packagetrack(int citizenSSN, int requestID)
        {
            string query = "SELECT CitizenRequests.*, Inmates.First_name, Inmates.Middle_name, Inmates.Last_name FROM CitizenRequests, Request_to, Inmates WHERE CitizenRequests.Request_ID = Request_to.Request_ID AND Request_to.ID = Inmates.ID AND CitizenRequests.Citizen_SSN = " + citizenSSN + " AND CitizenRequests.Request_ID = " + requestID + ";";
            DataTable result = dbMan.ExecuteReader(query);
            if (result == null || result.Rows.Count == 0) return null;
            return DEFS.ConvertCitizenRequestRowToObject(result.Rows[0]);
        }
        public DataTable GetDisciplinaryIncidents(string inmateID) // gets disciplinary incidents for an inmate
        {
            string query = "SELECT Disciplinary_incednet.* FROM Disciplinary_incednet, Caused_incident WHERE Disciplinary_incednet.Incident_ID = Caused_incident.Incident_ID AND Caused_incident.ID = '" + inmateID + "';";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetCrime(string inmateID) // gets crime for an inmate used in citizan
        {
            string query = "SELECT * FROM Crime WHERE InmateID = '" + inmateID + "';";
            return dbMan.ExecuteReader(query);
        }
        public bool MoveInmate(string inmateID, int cellID) // moves inmate to a new cell
        {
            string query = "UPDATE Inmates SET Cell_Number = " + cellID + " WHERE ID = '" + inmateID + "';";
            int result = dbMan.ExecuteNonQuery(query);
            return result > 0;
        }
        public Cell GetCell(int cellNumber) // gets cell by cell number
        {
            string query = "SELECT * FROM Cell WHERE Cell_Number = " + cellNumber + ";";
            DataTable cellResult = dbMan.ExecuteReader(query);
            if (cellResult == null || cellResult.Rows.Count == 0) return null;
            return DEFS.ConvertCellRowToObject(cellResult.Rows[0]);
        }
        public bool RecordDisciplinaryIncident(int incidentID, string inmateID, string incidentDescription, string incidentDate) // record disciplinary incident
        {
            string incidentQuery = "INSERT INTO Disciplinary_incednet (Incident_ID, incident_discription, Date) VALUES (" + incidentID + ", '" + incidentDescription + "', '" + incidentDate + "');";
            int result = dbMan.ExecuteNonQuery(incidentQuery);

            if (result == 0)
            {
                return false;
            }

            string linkQuery = "INSERT INTO Caused_incident (ID, Incident_ID) VALUES ('" + inmateID + "', " + incidentID + ");";
            dbMan.ExecuteNonQuery(linkQuery);

            return true;
        }
        public bool AddHeadcountLog(string guardID, int count, string date) // insert daily headcount log used in gaurd
        {
            string query = "INSERT INTO Headcout_log (ID, count, Date) VALUES ('" + guardID + "', " + count + ", '" + date + "');";
            int result = dbMan.ExecuteNonQuery(query);
            return result > 0;
        }
        public DataTable GetHeadcountLogs() // get headcount logs with guard name  and order them in descending order according to date
        {
            string query = "SELECT Headcout_log.ID, Staff.First_name, Staff.Middle_name, Staff.Last_name, Headcout_log.Date, Headcout_log.count FROM Headcout_log, Staff WHERE Headcout_log.ID = Staff.ID ORDER BY Headcout_log.Date DESC;";
            return dbMan.ExecuteReader(query);
        }

        public bool UpdateAccessLevel(string username, string newAccessLevel)
        {
            string query = "UPDATE Accounts SET Access_level = '" + newAccessLevel + "' WHERE User_name = '" + username + "';";
            return dbMan.ExecuteNonQuery(query) > 0;
        }

        public int GetMostRecentRequest()
        {
            string query = "SELECT CAST(IDENT_CURRENT('CitizenRequests') AS INT);";
            object result = dbMan.ExecuteScalar(query);

            return (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
        }


        // ================= MANAGERIAL LEVEL REPORTS =================
        public int GetTotalInmatesCount()
        {
            return Convert.ToInt32(dbMan.ExecuteScalar("SELECT COUNT(*) FROM Inmates;"));
        }

        public int GetTotalStaffCount()
        {
            return Convert.ToInt32(dbMan.ExecuteScalar("SELECT COUNT(*) FROM Staff;"));
        }

        public int GetTotalIncidentsCount()
        {
            return Convert.ToInt32(dbMan.ExecuteScalar("SELECT COUNT(*) FROM Disciplinary_incednet;"));
        }

        public double GetAverageStaffWage()
        {
            return Convert.ToDouble(dbMan.ExecuteScalar("SELECT ISNULL(AVG(Wage), 0) FROM Staff;"));
        }

        // ================= DETAILED STATISTICAL REPORTS =================
        public DataTable GetInmateBehaviorReport()
        {
            string query = "SELECT i.ID, i.First_name + ' ' + i.Last_name AS Inmate_Name, COUNT(c.Incident_ID) AS Incident_Count " +
                           "FROM Inmates i " +
                           "JOIN Caused_incident c ON i.ID = c.ID " +
                           "GROUP BY i.ID, i.First_name, i.Last_name " +
                           "ORDER BY Incident_Count DESC;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetCellOccupancyReport()
        {
            string query = "SELECT c.Block, COUNT(DISTINCT c.Cell_Number) AS Total_Cells, COUNT(i.ID) AS Inmate_Count " +
                           "FROM Cell c " +
                           "LEFT JOIN Inmates i ON c.Cell_Number = i.Cell_Number " +
                           "GROUP BY c.Block " +
                           "ORDER BY c.Block ASC;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetRequestStatusReport()
        {
            string query = "SELECT Status, COUNT(*) AS Total " +
                           "FROM CitizenRequests " +
                           "GROUP BY Status " +
                           "ORDER BY Total DESC;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetBloodTypeReport()
        {
            string query = "SELECT Blood_Type, COUNT(*) AS Total " +
                           "FROM MedicalLog " +
                           "GROUP BY Blood_Type " +
                           "ORDER BY Total DESC;";
            return dbMan.ExecuteReader(query);
        }
    }
    }

