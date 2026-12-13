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
    }
}
