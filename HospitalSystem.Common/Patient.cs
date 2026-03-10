using System;

namespace HospitalSystem.Common
{
    public delegate void DiagnosisHandler(string message);

    public class Patient : MedicalEntity
    {
        public string Diagnosis { get; set; }
        public int Age { get; set; }
        private static readonly Random _rnd = new Random();
        public event DiagnosisHandler OnDiagnosisAssigned;

        public Patient(string name, int age) : base(name) { Age = age; }

        public static Patient CreateNew()
        {
            string[] names = { "Alexander", "Mary", "Dmitry", "Anna", "Sergey" };
            string[] diagnoses = { "Flu", "Cold", "Sore Throat", "Healthy" };

            var p = new Patient(names[_rnd.Next(names.Length)], _rnd.Next(18, 80));
            p.SetDiagnosis(diagnoses[_rnd.Next(diagnoses.Length)]);
            return p;
        }

        public void SetDiagnosis(string diagnosis)
        {
            Diagnosis = diagnosis;
            OnDiagnosisAssigned?.Invoke($"Patient {Name} received diagnosis: {diagnosis}");
        }

        public override string GetSummary() => base.GetSummary() + $" | Age: {Age} | Diagnosis: {Diagnosis ?? "None"}";
    }
}