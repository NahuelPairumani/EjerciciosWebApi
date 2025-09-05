namespace EjeciciosCSharp.Models
{
    public class StackRequest
    {
        public string Operacion { get; set; } // "push" o "pop"
        public int? Valor { get; set; } // Valor solo necesario para push
    }
}
