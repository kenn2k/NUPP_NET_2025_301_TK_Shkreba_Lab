using System;

namespace HospitalSystem.Common
{
    public abstract class MedicalEntity
    {
        
        public static int TotalEntitiesCreated;

        public Guid Id { get; set; }
        public string Name { get; set; }

        
        static MedicalEntity()
        {
            TotalEntitiesCreated = 0;
        }

        
        public MedicalEntity(string name)
        {
            Id = Guid.NewGuid();
            Name = name;
            TotalEntitiesCreated++;
        }

        
        public virtual string GetSummary()
        {
            return $"ID: {Id}, Name: {Name}";
        }

        
        public static void ShowTotal()
        {
            Console.WriteLine($"Total medical entities in system: {TotalEntitiesCreated}");
        }
    }
}