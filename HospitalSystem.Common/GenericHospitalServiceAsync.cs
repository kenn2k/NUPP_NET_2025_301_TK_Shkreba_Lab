using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalSystem.Infrastructure;
using HospitalSystem.Infrastructure.Models;

namespace HospitalSystem.Common
{
    public class GenericHospitalServiceAsync<T> : ICrudServiceAsync<T> where T : class
    {
        private readonly IRepository<T> _repository;
        private readonly HospitalSystemContext _context;

        public GenericHospitalServiceAsync(IRepository<T> repository, HospitalSystemContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<bool> CreateAsync(T element)
        {
            await _repository.AddAsync(element);
            return true;
        }

        public async Task<IEnumerable<T>> ReadAllAsync() => await _repository.GetAllAsync();

        public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            var all = await _repository.GetAllAsync();
            return all.Skip((page - 1) * amount).Take(amount);
        }

        public async Task<T> ReadAsync(Guid id) => throw new NotSupportedException("Use Int Id");

        public async Task<bool> UpdateAsync(T element) { await _repository.UpdateAsync(element); return true; }

        public async Task<bool> RemoveAsync(T element) { await _repository.DeleteAsync(element); return true; }

        public async Task<bool> SaveAsync()
        {
            await _context.SaveChangesAsync();
            return true;
        }

        public IEnumerator<T> GetEnumerator() => ReadAllAsync().Result.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}