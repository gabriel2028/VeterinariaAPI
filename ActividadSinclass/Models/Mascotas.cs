using ActividadSinclass.Models;
namespace ActividadSinclass.Models
{
    public class Mascota
    {
        public int Id { get; private set; }
        public string? Nombre { get; set; } 
        public int ClienteId { get; set; }
        public Cliente? Duenio {get; set;}

        public int VeterinarioId { get; set; }
        public Veterinario? Veterinario { get; set; }
    }
}