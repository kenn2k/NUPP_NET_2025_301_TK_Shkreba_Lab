namespace HospitalSystem.REST.Models
{
    public class PatientDto
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
    }
}