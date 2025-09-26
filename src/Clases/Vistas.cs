using EspacioCadete;
using EspacioPedido;
namespace EspacioVista
{
    public static class InterfazUsuario
    {
        // metodo para mostrar todos los pedidos de una lista
        public static void VerTablaPedidos(List<Pedido> pedidos, string header)
        {
            if (!string.IsNullOrEmpty(header)) Console.WriteLine(header);
            foreach (var p in pedidos)
            {
                Console.WriteLine(p.InfoFila());
            }
        }
        // metodo para mostrar todos los cadetes de una lista
        public static void VerTablaCadetes(List<Cadete> cadetes, string header)
        {
            if (!string.IsNullOrEmpty(header)) Console.WriteLine(header);
            foreach (var c in cadetes)
            {
                Console.WriteLine(c.InfoFila());
            }
        }
        // impresión del menu de carga
        public static void MenuDeCarga()
        {
            Console.Clear();
            Console.WriteLine("\t===FUENTES DE DATOS===");
            Console.WriteLine("1- JSON");
            Console.WriteLine("2- CSV");
            Console.WriteLine("ESC = SALIR");
            Console.WriteLine($"Seleccione su origen de datos (PRECIONE LA TECLA)");
        }
        // impresiond del menu pricipal de operaciones
        public static void MenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine("\t\t===TALLER DE LENGUAJES 2===");
            Console.WriteLine($"\n\t===MENU PRINCIPAL===");
            Console.WriteLine("\n\t1. Tomar Pedido");
            Console.WriteLine("\t2. Asignar pedido");
            Console.WriteLine("\t3. Cambiar de estado un pedido");
            Console.WriteLine("\t4. Reasignar pedido");
            Console.WriteLine("\t5. Salir");
        }
    }
}