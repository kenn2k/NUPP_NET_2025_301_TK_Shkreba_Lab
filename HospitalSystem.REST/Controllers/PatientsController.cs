using HospitalSystem.Common;
using HospitalSystem.Infrastructure; 
using HospitalSystem.Infrastructure.Models;
using HospitalSystem.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalSystem.REST.Controllers
{
    [Authorize] 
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
        [Authorize(Roles = "Admin,Doctor,Patient")] 
        public async Task<ActionResult<IEnumerable<PatientModel>>> GetAll()
        {
            var patients = await _service.ReadAllAsync();
            return Ok(patients);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Doctor,Patient")]
        public async Task<ActionResult<PatientModel>> GetById(Guid id) 
        {
            var patient = await _service.ReadAsync(id); 
            if (patient == null) return NotFound();
            return Ok(patient);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Doctor")] 
        public async Task<ActionResult> Create(PatientDto dto)
        {
            var newPatient = new PatientModel
            {
                Id = Guid.NewGuid(), 
                Name = dto.Name,
                Age = dto.Age,
                Diagnosis = dto.Diagnosis
            };
            await _service.CreateAsync(newPatient);


            return CreatedAtAction(nameof(GetById), new { id = newPatient.Id }, newPatient);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> Delete(Guid id)
        {
            var patient = await _service.ReadAsync(id);
            if (patient == null) return NotFound();

            await _service.RemoveAsync(patient);
            return NoContent();
        }
    }
}