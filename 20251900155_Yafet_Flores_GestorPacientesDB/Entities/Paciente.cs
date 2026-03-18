namespace _20251900155_Yafet_Flores_GestorPacientesDB.Entities
{
    public class Paciente
    {

        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string NumeroIdentidad { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public bool Activo { get; set; } = true;

    }
}
