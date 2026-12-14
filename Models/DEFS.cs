using Checkpoint_19_Database.Database;
using System.Data;

namespace Checkpoint_19_Database.Models
{

    public class DEFS
    {
        public enum CellType { HOLDING, MEDICAL, PROTECTIVE_CUSTODY, SOLITARY, DORMITORY, DOUBLE, SINGLE }
        public enum AccessLevel { CITIZEN, GUARD, MEDICAL_STAFF, ADMINISTRATION, WARDEN, NONE };

        public static Inmate ConvertInmateRowToObject(DataRow inmateRow) {
            Inmate inmate = new Inmate();
            inmate.inmateID = Convert.ToString(inmateRow["ID"]);
            inmate.SSID = Convert.ToInt32(inmateRow["SSID"]);
            inmate.firstName = Convert.ToString(inmateRow["First_name"]);
            inmate.middleName = Convert.ToString(inmateRow["Middle_name"]);
            inmate.lastName = Convert.ToString(inmateRow["Last_name"]);
            inmate.admissionDate = Convert.ToString(inmateRow["Admission_date"]);
            inmate.releaseDate = Convert.ToString(inmateRow["Release_date"]);
            inmate.cellNumber = Convert.ToInt16(inmateRow["Cell_Number"]);
            return inmate;
        }

        public static MedicalLog ConvertMedicalLogResultToObject(string inmateID, DataRow medicalLogRow, DataTable allergies, DataTable surgeries, DataTable illnesses) {
            MedicalLog medicalLog = new MedicalLog();
            medicalLog.inmateID = inmateID;
            medicalLog.bloodType = Convert.ToString(medicalLogRow["Blood_Type"]);
            foreach (DataRow allergy in allergies.Rows) medicalLog.allergies.Add(Convert.ToString(allergy["Allergy"]));
            foreach (DataRow surgery in surgeries.Rows) medicalLog.surgicalHistory.Add(Convert.ToString(surgery["Surgical_History"]));
            foreach (DataRow illness in illnesses.Rows) medicalLog.chronicIllnesses.Add(Convert.ToString(illness["Chronic_Illness"]));
            return medicalLog;
        }

        public static CitizenRequest ConvertCitizenRequestRowToObject(DataRow citizenRequest)
        {
            CitizenRequest request = new CitizenRequest();
            request.requestID = Convert.ToInt32(citizenRequest["Request_ID"]);
            request.status = Convert.ToString(citizenRequest["Status"]);
            request.requestDetails = Convert.ToString(citizenRequest["Request_detials"]);
            request.citizenSSN = Convert.ToInt32(citizenRequest["Citizen_SSN"]);
            return request;
        }
        public static Cell ConvertCellRowToObject(DataRow cellRow)
        {
            Cell cell = new Cell();
            cell.cellNumber = Convert.ToInt32(cellRow["Cell_Number"]);
            cell.block = Convert.ToInt32(cellRow["Block"]);
            cell.floor = Convert.ToInt32(cellRow["Floor"]);

            return cell;
        }
        public static Citizen ConvertCitizenRowToObject(DataRow cellRow)
        {
            Citizen citizen=new Citizen();
            citizen.ssn = Convert.ToInt32(cellRow["SSN"]);
            citizen.firstName = Convert.ToString(cellRow["First_Name"]);
            citizen.middleName = Convert.ToString(cellRow["Middle_Name"]);
            citizen.lastName = Convert.ToString(cellRow["Last_Name"]);
            return citizen;
           
        }
        public static Staff ConvertStaffRowToObject(DataRow cellRow)
        {
            Staff staff = new Staff();
            staff.id = Convert.ToInt32(cellRow["ID"]);
            staff.ssn = Convert.ToInt32(cellRow["SSN"]);
            staff.firstName = Convert.ToString(cellRow["First_Name"]);
            staff.middleName = Convert.ToString(cellRow["Middle_Name"]);
            staff.lastName = Convert.ToString(cellRow["Last_Name"]);
            staff.wage = Convert.ToDouble(cellRow["Wage"]);
            return staff;

        }
        public static Guard ConvertGuardRowToObject(DataRow cellRow)
        {


            Guard guard = new Guard();
            guard.id = Convert.ToInt32(cellRow["ID"]);
            guard.ssn = Convert.ToInt32(cellRow["SSN"]);
            guard.firstName = Convert.ToString(cellRow["First_Name"]);
            guard.middleName = Convert.ToString(cellRow["Middle_Name"]);
            guard.lastName = Convert.ToString(cellRow["Last_Name"]);
            guard.wage = Convert.ToDouble(cellRow["Wage"]);
            guard.assignedCell = Convert.ToInt32(cellRow["Cell_Number"]);
            return guard;
        }

        public static DisciplinaryIncident ConvertDisciplinaryIncidenRowToObject(DataRow cellRow)
        {
            DisciplinaryIncident disciplinaryIncident = new DisciplinaryIncident();
            disciplinaryIncident.incidentId = Convert.ToInt32(cellRow["Incident_ID"]);
            disciplinaryIncident.incidentDescription = Convert.ToString(cellRow["incident_discription"]);
            disciplinaryIncident.date = Convert.ToString(cellRow["Date"]);
            return disciplinaryIncident;


        }

        public static string GetFormattedCellString(Cell cell)
        {
            string cellForm = cell.cellNumber + " - Block " + cell.block + " (Floor " + cell.floor + ")";
            return cellForm;
        }

        public static PackageStatus ConvertPackageStatusRowToObject(DataRow cellRow)
        {
            PackageStatus packageStatus = new PackageStatus();
            packageStatus.requestID = Convert.ToInt32(cellRow["Request_ID"]);
            packageStatus.inmateName = Convert.ToString(cellRow["First_name"]) + " " + Convert.ToString(cellRow["Middle_name"]) + " " + Convert.ToString(cellRow["Last_name"]);
            packageStatus.details = Convert.ToString(cellRow["Request_detials"]);
            packageStatus.status = Convert.ToString(cellRow["Status"]);
            return packageStatus;

        }

        public static HeadcountLog ConvertHeadcountLogRowToObject(DataRow cellRow) {
            HeadcountLog log = new HeadcountLog();
            log.guardID = Convert.ToInt32(cellRow["ID"]);
            log.guardName = Convert.ToString(cellRow["First_name"]) + " " + Convert.ToString(cellRow["Middle_name"]) + " " + Convert.ToString(cellRow["Last_name"]);
            log.count = Convert.ToInt32(cellRow["count"]);
            log.date = Convert.ToString(cellRow["Date"]);
            return log;
        }

    }
}
