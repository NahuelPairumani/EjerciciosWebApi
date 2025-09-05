namespace EjeciciosCSharp.Models
{
    public class Calculadora : ICalculadora
    {
        public double Sumar(double a, double b)
        {
            return a + b;
        }
        public double Restar(double a, double b)
        {
            return a - b;
        }
    }
}
