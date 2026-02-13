namespace HospitalSystem.Common
{
    
    public delegate void DiagnosisHandler(string message);

    public class Patient : MedicalEntity
    {
        public string Diagnosis { get; set; }
        public int Age { get; set; }

        
        public event DiagnosisHandler OnDiagnosisAssigned;

        public Patient(string name, int age) : base(name)
        {
            Age = age;
        }

        public void SetDiagnosis(string diagnosis)
        {
            Diagnosis = diagnosis;
            
            OnDiagnosisAssigned?.Invoke($"Patient {Name} received diagnosis: {diagnosis}");
        }

        public override string GetSummary()
        {
            return base.GetSummary() + $" | Age: {Age} | Diagnosis: {Diagnosis ?? "None"}";
        }
    }
}