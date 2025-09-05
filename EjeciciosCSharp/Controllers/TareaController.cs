using EjeciciosCSharp.Helpers;
using EjeciciosCSharp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EjeciciosCSharp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TareaController : ControllerBase
    {
        // 10 ejercicios
        #region 1 Diccionario de Traducciones
        private static readonly Dictionary<string, string> diccionario = new ()
        {
            { "apple", "manzana" },
            { "banana", "banana" },
            { "house", "casa" },
            { "car", "auto" },
            { "dog", "perro" },
            { "cat", "gato" }
        };

        [HttpGet("traducir/{palabra}")]
        public IActionResult Traducir(string palabra)
        {
            try
            {
                if (diccionario.TryGetValue(palabra, out string traduccion))
                    return Ok($"La palabra '{palabra}' en español es: {traduccion}");
                else
                    return NotFound($"No se encontró traducción para '{palabra}'");
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }
        #endregion

        #region 2 Contador de Palabras
        [HttpPost("contar-palabras")]
        public IActionResult ContarPalabras([FromBody] string texto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(texto)) //esta vacio?
                    throw new Exception("El texto no puede estar vacío");

                string[] palabras = texto.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                int cantidad = palabras.Length;

                return Ok($"El texto contiene {cantidad} palabra(s).");
            }
            catch (Exception error)
            {
                return BadRequest(error.Message); //retorna estado 
            }
        }
        #endregion

        #region 3 Stack de Operaciones
        private static readonly Stack<int> pila = new Stack<int>();

        [HttpPost("stack")]
        public IActionResult StackOperaciones([FromBody] StackRequest request) //recibe json de clase StackRequest para manejar push y pop con Operacion e insertar Valor
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.Operacion))
                    throw new Exception("Debe enviar la operación ('push' o 'pop')");

                string op = request.Operacion.ToLower();
                if (op == "push")
                {
                    if (!request.Valor.HasValue)
                        throw new Exception("Enviar un valor para la operación push");

                    pila.Push(request.Valor.Value);
                    return Ok($"Se agregó {request.Valor.Value} a la pila. Estado actual: [{JsonHelper.ToJson(pila)}]");
                }
                else if (op == "pop")
                {
                    if (pila.Count == 0)
                        throw new Exception("La pila está vacía, no se puede hacer pop");

                    int valor = pila.Pop();
                    return Ok($"Se removió {valor} de la pila. Estado actual: [{JsonHelper.ToJson(pila)}]");
                }
                else
                {
                    throw new Exception("Operación no válida. Use 'push' o 'pop'");
                }
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }

        #endregion

        #region 4 Clase Producto
        [HttpGet("productos")]
        public IActionResult ObtenerProductos()
        {
            try
            {
                var productos = new List<Producto>
                {
                    new Producto { Id = 1, Nombre = "Manzana", Precio = 0.5 },
                    new Producto { Id = 2, Nombre = "Banana", Precio = 0.7 },
                    new Producto { Id = 3, Nombre = "Leche", Precio = 1.2 }
                };
                return Ok(productos);
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }
        #endregion

        #region 5 Herencia: Empleado y Gerente
        [HttpGet("empleados")]
        public IActionResult ObtenerEmpleados()
        {
            try
            {
                var listaEmpleados = new List<Empleado>
                {
                    new Empleado { Id = 1, Nombre = "Juan", Salario = 1500 },
                    new Empleado { Id = 2, Nombre = "Maria", Salario = 1600 },
                    new Gerente { Id = 3, Nombre = "Carlos", Salario = 3000, Departamento = "Ventas" },
                    new Gerente { Id = 4, Nombre = "Ana", Salario = 3200, Departamento = "Marketing" }
                };
                return Ok(listaEmpleados);
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }
        #endregion

        #region 6 Interfaces: ICalculadora
        [HttpPost("calcular")]
        public IActionResult Calcular([FromBody] CalcularRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.Operacion))
                    throw new Exception("Debe enviar la operacion sumar o restar");

                ICalculadora calc = new Calculadora();
                double resultado;
                string op = request.Operacion.ToLower();

                if (op == "sumar")
                {
                    resultado = calc.Sumar(request.Numero1, request.Numero2);
                }
                else if (op == "restar")
                {
                    resultado = calc.Restar(request.Numero1, request.Numero2);
                }
                else
                {
                    throw new Exception("Operación no válida. Use 'sumar' o 'restar'");
                }
                return Ok($"El resultado de {op} es: {resultado}");
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }
        #endregion

        #region 7 Coleccciones Genéricas: Dinámica

        private static readonly List<string> listaItems = new List<string>();

        [HttpPost("agregar-item")]
        public IActionResult AgregarItem([FromBody] ItemRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.Item))
                    throw new Exception("Debe enviar un item valido");

                listaItems.Add(request.Item);
                return Ok(JsonHelper.ToJson(listaItems));
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }
        #endregion

        #region 8 Colecciones Genericas : Queve para Pedidos

        private static readonly Queue<string> colaPedidos = new Queue<string>();

        [HttpPost("encolar-pedido")]
        public IActionResult EncolarPedido([FromBody] PedidoRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.Pedido))
                    throw new Exception("Debe enviar un pedido válido");

                colaPedidos.Enqueue(request.Pedido);
                return Ok(JsonHelper.ToJson(colaPedidos));
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }

        [HttpPost("atender-pedido")]
        public IActionResult AtenderPedido()
        {
            try
            {
                if (colaPedidos.Count == 0)
                    throw new Exception("No hay pedidos en la cola para atender");

                string pedidoAtendido = colaPedidos.Dequeue();
                return Ok(JsonHelper.ToJson(pedidoAtendido));
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }
        #endregion

        #region 9 Manejo de Errores y Validaciones
        [HttpGet("validar-edad/{edad}")]
        public IActionResult ValidarEdad(int edad)
        {
            try
            {
                if (edad < 18)
                    throw new Exception("Error: la edad debe ser mayor o igual a 18 años");

                return Ok($"Edad válida: {edad} años");
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }
        #endregion

        #region 10 LINQ y colecciones Filtrar Por Precio
        [HttpGet("usuarios/ordenados")]
        public IActionResult UsuariosOrdenados()
        {
            try
            {
                var usuarios = new List<Usuario>
                {
                    new Usuario { Id = 1, Nombre = "Juan", Edad = 25 },
                    new Usuario { Id = 2, Nombre = "Maria", Edad = 18 },
                    new Usuario { Id = 3, Nombre = "Carlos", Edad = 30 },
                    new Usuario { Id = 4, Nombre = "Ana", Edad = 22 }
                };

                var ordenadosAsc = usuarios.OrderBy(u => u.Edad).ToList();
                var ordenadosDesc = usuarios.OrderByDescending(u => u.Edad).ToList();

                return Ok(JsonHelper.ToJson(new { Ascendente = ordenadosAsc, Descendente = ordenadosDesc }));
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }
        #endregion
    }
}
