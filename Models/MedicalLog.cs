namespace Checkpoint_19_Database.Models
{
    public class MedicalLog
    {
        public string inmateID;
        public DEFS.BloodType bloodType;
        public List<string> allergies;
        public List<string> chronicIllnesses;
        public List<string> surgicalHistory;
    }
}
