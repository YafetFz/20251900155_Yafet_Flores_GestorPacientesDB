using _20251900155_Yafet_Flores_GestorPacientesDB.Entities;

namespace _20251900155_Yafet_Flores_GestorPacientesDB.Repositories
{
    public interface IPacienteRepository
    {
        Task<IEnumerable<Paciente>> GetAll();
        Task<Paciente> GetById(int id);
        Task Add(Paciente paciente);
        void Update(Paciente paciente);
        void Delete(Paciente paciente);
        Task Save();
    }
}
