namespace EjeciciosCSharp.Models
{
    public class Gerente : Empleado
    {
        public string Departamento { get; set; }

        public override string ObtenerInfo()
        {
            return $"Gerente: {Nombre}, Salario: {Salario}, Departamento: {Departamento}";
        }
    }
}
