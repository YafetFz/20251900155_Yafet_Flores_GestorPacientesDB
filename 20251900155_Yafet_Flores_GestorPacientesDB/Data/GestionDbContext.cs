using _20251900155_Yafet_Flores_GestorPacientesDB.Entities;
using Microsoft.EntityFrameworkCore;

namespace _20251900155_Yafet_Flores_GestorPacientesDB.Data
{
    public class GestionDbContext : DbContext
    {
        public GestionDbContext(DbContextOptions<GestionDbContext> options) : base(options) { }

        public DbSet<Paciente> Pacientes { get; set; }

    }
}
