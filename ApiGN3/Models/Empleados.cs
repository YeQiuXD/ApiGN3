using System.Data;

namespace ApiGN3.Models
{
    public class Empleados
    {
        public string? ClaveEmpleado { get; set; }
        public string NombreEmpleado { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string ClaveDepartamento { get; set; } = string.Empty;
    }
}
