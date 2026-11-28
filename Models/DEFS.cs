using System.Data;

namespace Checkpoint_19_Database.Models
{

    public class DEFS
    {
        public enum CellType { HOLDING, MEDICAL, PROTECTIVE_CUSTODY, SOLITARY, DORMITORY, DOUBLE, SINGLE }
        public enum AccessLevel { CITIZEN, GUARD, MEDICAL_STAFF, ADMINISTRATION, WARDEN, NONE };
        public enum BloodType { O, A, B, AB };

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
    }
}
