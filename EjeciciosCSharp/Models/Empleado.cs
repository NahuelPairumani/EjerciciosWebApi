namespace EjeciciosCSharp.Models
{
    // Clase base Empleado
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Salario { get; set; }

        // Método virtual para mostrar información
        public virtual string ObtenerInfo()
        {
            return $"Empleado: {Nombre}, Salario: {Salario}";
        }
    }
}
