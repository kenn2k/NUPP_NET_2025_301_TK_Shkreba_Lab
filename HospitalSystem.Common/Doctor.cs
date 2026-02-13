namespace HospitalSystem.Common
{
    public class Doctor : MedicalEntity
    {
        public string Specialization { get; set; }
        public int Experience { get; set; }

        public Doctor(string name, string spec, int exp) : base(name)
        {
            Specialization = spec;
            Experience = exp;
        }

        public override string GetSummary()
        {
            return base.GetSummary() + $" | Spec: {Specialization} | Exp: {Experience} years";
        }
    }
}