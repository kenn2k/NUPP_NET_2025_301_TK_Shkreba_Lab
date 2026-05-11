using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalSystem.Infrastructure.Models
{
    [Table("MedicalEntities")]
    public abstract class MedicalEntityModel
    {
        [Key]
        public int Id { get; set; } 
        public string Name { get; set; }
    }

    [Table("Patients")]
    public class PatientModel : MedicalEntityModel
    {
        public int Age { get; set; }
        public string Diagnosis { get; set; }

        
        public virtual MedicalCardModel MedicalCard { get; set; }

        
        public virtual ICollection<DoctorModel> Doctors { get; set; } = new List<DoctorModel>();
    }

    [Table("Doctors")]
    public class DoctorModel : MedicalEntityModel
    {
        public string Specialization { get; set; }
        public virtual ICollection<PatientModel> Patients { get; set; } = new List<PatientModel>();
    }

    [Table("MedicalCards")]
    public class MedicalCardModel
    {
        [Key]
        public int Id { get; set; }
        public string Info { get; set; }
        public int PatientId { get; set; }
        public virtual PatientModel Patient { get; set; }
    }
}