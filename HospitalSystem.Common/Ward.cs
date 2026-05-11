    using System;

    namespace HospitalSystem.Common
    {
        public class Ward
        {
            public Guid Id { get; set; } = Guid.NewGuid();
            public int Number { get; set; }
            public int Capacity { get; set; }

            public Ward(int number, int capacity)
            {
                Number = number;
                Capacity = capacity;
            }
        }
    }