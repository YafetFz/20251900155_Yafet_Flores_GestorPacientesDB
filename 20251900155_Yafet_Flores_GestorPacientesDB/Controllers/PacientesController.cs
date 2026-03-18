
using _20251900155_Yafet_Flores_GestorPacientesDB.Entities;
using _20251900155_Yafet_Flores_GestorPacientesDB.Service;
using Microsoft.AspNetCore.Mvc;

namespace _20251900155_Yafet_Flores_GestorPacientesDB.Controllers
{

    [ApiController]
    [Route("api/[controller]")]

    public class PacientesController : ControllerBase
    {
        private readonly PacienteService _service;

        public PacientesController(PacienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
            => Ok(await _service.ObtenerTodos());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
            => Ok(await _service.ObtenerPorId(id));

        [HttpPost]
        public async Task<IActionResult> Post(Paciente paciente)
        {
            await _service.Crear(paciente);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Put(Paciente paciente)
        {
            await _service.Actualizar(paciente);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Eliminar(id);
            return Ok();
        }
    }
}
