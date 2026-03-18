
using _20251900155_Yafet_Flores_GestorPacientesDB.Entities;
using _20251900155_Yafet_Flores_GestorPacientesDB.Repositories;

namespace _20251900155_Yafet_Flores_GestorPacientesDB.Service
{
    public class PacienteService
    {
        private readonly IPacienteRepository _repo;

        public PacienteService(IPacienteRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Paciente>> ObtenerTodos()
        {
            return await _repo.GetAll();
        }

        public async Task<Paciente> ObtenerPorId(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task Crear(Paciente paciente)
        {
           
            if (string.IsNullOrWhiteSpace(paciente.NombreCompleto))
                throw new Exception("NombreCompleto no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(paciente.NumeroIdentidad) || paciente.NumeroIdentidad.Length != 13)
                throw new Exception("Identidad no puede estar vacía y debe tener una longitud de 13 caracteres.");

            if (string.IsNullOrWhiteSpace(paciente.Telefono) || paciente.Telefono.Length < 8)
                throw new Exception("El teléfono no puede estar vacío y debe tener al menos 8 dígitos.");

            if (paciente.FechaNacimiento > DateTime.Now)
                throw new Exception("La fecha de nacimiento no puede ser mayor a la actual.");

            await _repo.Add(paciente);
            await _repo.Save();
        }

        public async Task Actualizar(Paciente paciente)
        {
            
            _repo.Update(paciente);
            await _repo.Save();
        }

        public async Task Eliminar(int id)
        {
            var paciente = await _repo.GetById(id);
            if (paciente != null)
            {
                
                paciente.Activo = false;
                _repo.Update(paciente);
                await _repo.Save();
            }
        }

    }
}
