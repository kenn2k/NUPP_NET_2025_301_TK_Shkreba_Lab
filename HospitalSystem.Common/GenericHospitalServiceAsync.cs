using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HospitalSystem.Common
{
    public class GenericHospitalServiceAsync<T> : ICrudServiceAsync<T> where T : class
    {
        private readonly List<T> _items = new List<T>();
        private readonly string _filePath;
        private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

        // ОСЬ ЦЕЙ КОНСТРУКТОР, ЯКОГО НЕ ВИСТАЧАЛО:
        public GenericHospitalServiceAsync(string fileName)
        {
            _filePath = fileName;
        }

        public async Task<bool> CreateAsync(T element)
        {
            await _lock.WaitAsync();
            try
            {
                _items.Add(element);
                return true;
            }
            finally { _lock.Release(); }
        }

        public async Task<IEnumerable<T>> ReadAllAsync() => _items.ToList();

        public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            return _items.Skip((page - 1) * amount).Take(amount).ToList();
        }

        public async Task<T> ReadAsync(Guid id)
        {
            return _items.FirstOrDefault(x => (Guid)x.GetType().GetProperty("Id")?.GetValue(x) == id);
        }

        public async Task<bool> UpdateAsync(T element) => true;

        public async Task<bool> RemoveAsync(T element)
        {
            await _lock.WaitAsync();
            try { return _items.Remove(element); }
            finally { _lock.Release(); }
        }

        public async Task<bool> SaveAsync()
        {
            await _lock.WaitAsync();
            try
            {
                var json = JsonSerializer.Serialize(_items);
                await File.WriteAllTextAsync(_filePath, json);
                return true;
            }
            catch { return false; }
            finally { _lock.Release(); }
        }

        public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}