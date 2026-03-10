using System;
using System.Collections.Generic;
using System.Linq;

namespace HospitalSystem.Common
{
    public class GenericHospitalService<T> : ICrudService<T> where T : class
    {
        private readonly List<T> _items = new List<T>();

        public void Create(T element) => _items.Add(element);

        public IEnumerable<T> ReadAll() => _items;

        public T Read(Guid id)
        {
            
            return _items.FirstOrDefault(x => (Guid)x.GetType().GetProperty("Id")?.GetValue(x) == id);
        }

        public void Update(T element)
        { }

        public void Remove(T element) => _items.Remove(element);
    }
}