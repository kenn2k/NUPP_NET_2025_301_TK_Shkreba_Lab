
namespace HospitalSystem.Common
{
    public class Bus : MedicalEntity
    {
        public int Capacity { get; set; }
        public Bus(string name, int capacity) : base(name) => Capacity = capacity;

        public static Bus CreateNew() => new Bus("Автобус-" + Guid.NewGuid().ToString().Substring(0, 4), new Random().Next(10, 50));
    }
}