
using _20251900155_Yafet_Flores_GestorPacientesDB.Entities;
using _20251900155_Yafet_Flores_GestorPacientesDB.Data;
using Microsoft.EntityFrameworkCore;

namespace _20251900155_Yafet_Flores_GestorPacientesDB.Repositories
{
    public class PacienteRepository : IPacienteRepository
    {
        private readonly GestionDbContext _context;

        public PacienteRepository(GestionDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Paciente>> GetAll()
        {
            
            return await _context.Pacientes.Where(p => p.Activo).ToListAsync();
        }

        public async Task<Paciente> GetById(int id)
        {
            return await _context.Pacientes.FindAsync(id);
        }

        public async Task Add(Paciente paciente)
        {
            await _context.Pacientes.AddAsync(paciente);
        }

        public void Update(Paciente paciente)
        {
            _context.Pacientes.Update(paciente);
        }

        public void Delete(Paciente paciente)
        {
          
            _context.Pacientes.Remove(paciente);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
