using Microsoft.AspNetCore.Mvc;
using HospitalSystem.Common;
using HospitalSystem.Infrastructure.Models;
using HospitalSystem.REST.Models;

namespace HospitalSystem.REST.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly ICrudServiceAsync<PatientModel> _service;

        public PatientsController(ICrudServiceAsync<PatientModel> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientModel>>> GetAll()
        {
            var patients = await _service.ReadAllAsync();
            return Ok(patients);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PatientModel>> GetById(int id)
        {
            var all = await _service.ReadAllAsync();
            var patient = all.FirstOrDefault(p => p.Id == id);

            if (patient == null) return NotFound(); 
            return Ok(patient);
        }

        [HttpPost]
        public async Task<ActionResult> Create(PatientDto dto)
        {
            var newPatient = new PatientModel { Name = dto.Name, Age = dto.Age, Diagnosis = dto.Diagnosis };
            await _service.CreateAsync(newPatient);
            await _service.SaveAsync();

            return CreatedAtAction(nameof(GetById), new { id = newPatient.Id }, newPatient); 
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var all = await _service.ReadAllAsync();
            var patient = all.FirstOrDefault(p => p.Id == id);
            if (patient == null) return NotFound();

            await _service.RemoveAsync(patient);
            await _service.SaveAsync();
            return NoContent();
        }
    }
}