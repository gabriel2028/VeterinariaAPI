using ActividadSinclass.Models;
namespace ActividadSinclass.Models
{
    public class Cliente
    {
        public int Id { get; private set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? Telefono { get; set; }

        public List<Mascota>? Mascotas { get; set; }
    }
}
