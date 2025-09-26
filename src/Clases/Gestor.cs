using EspacioCadete;
using EspacioCadeteria;
using EspacioDatos;
using EspacioCliente;
using EspacioControl;
using EspacioPedido;
namespace EspacioGestor
{
    // clase estatica para la gestión de la cadetería
    public class Gestor
    {
        private const int IDincio = 200;    /* constante para iniciar los nuevos pedidos */
        private static int IDpedidos = IDincio; /* contador para los nuevos pedidos tomados */

        // metodo para tomar los datos de un cliente y pedido;
        public Pedido TomarPedido()
        {
            Console.Clear();
            // formulario para los datos del cliente y el pedido
            Console.WriteLine("=== FORMULARIO ===");
            string nombre = Control.IngresarDato("Nombre del cliente: ");
            string telefono = Control.IngresarTelefono();
            string direccion = Control.IngresarDato("Direccion del cliente: ");
            string referencia = Control.IngresarDato("Referencia del domicilio: ");
            Cliente NuevoCliente = new(nombre, telefono, direccion, referencia);
            string info = Control.IngresarDato("Contenido del pedido: ");
            return new Pedido(IDpedidos++, info, NuevoCliente, Estados.Pendiente);
        }
        // metodo para leer todos los datos desde los csv
        public Cadeteria LoadFromCSV(string path, string FileCadeteria, string FileCadetes, string FilePedidos)
        {
            ReaderCSV Lector = new();
            // listas con la informacion de los cadetes y pedidos por separados
            Cadeteria cadeteria = Lector.LeerCadeteria(path, FileCadeteria);
            List<Cadete> cadetes = Lector.LeerCadetes(path, FileCadetes);
            List<Pedido> pedidos = Lector.LeerPedidos(path, FilePedidos);
            // agregar los cadetes y pedidos a la cadeteria
            cadeteria.AgregarCadete(cadetes);
            cadeteria.AgregarPedido(pedidos);
            // distribucion de los pedidos en entre los cadetes
            DistribuirPedidos(cadeteria.Cadetes,cadeteria.Pedidos);
            return cadeteria;
        }
        // metodo para leer todos los datos desde los json
        public Cadeteria LoadFromJSON(string path, string FileCadeteria, string FileCadetes, string FilePedidos)
        {
            ReaderJSON Lector = new();
            // listas con la informacion de los cadetes y pedidos por separados
            Cadeteria cadeteria = Lector.LeerCadeteria(path, FileCadeteria);
            List<Cadete> cadetes = Lector.LeerCadetes(path, FileCadetes);
            List<Pedido> pedidos = Lector.LeerPedidos(path, FilePedidos);
            // agregar los cadetes y pedidos a la cadeteria
            cadeteria.AgregarCadete(cadetes);
            cadeteria.AgregarPedido(pedidos);
            // distribucion de los pedidos en entre los cadetes
            DistribuirPedidos(cadeteria.Cadetes,cadeteria.Pedidos);
            return cadeteria;
        }
        // metodo para distribuir los pedidos de una lista
        private void DistribuirPedidos(List<Cadete> cadetes, List<Pedido> pedidos)
        {
            // variable para la cantidad de pedidos para cada cadete
            int PedidosXCadete = pedidos.Count / cadetes.Count;
            // posible excedente de la división
            int Excedente = pedidos.Count % cadetes.Count;
            // indice para recorrer la lista de pedidos
            int IndicePedido = 0;
            // bucle para recorrer la lista de cadetes
            for (int i = 0; i < cadetes.Count; i++)
            {
                // si el cadete es el ultimo de la lista recibirá los pedidos mas el excedente
                if (i == cadetes.Count - 1) PedidosXCadete += Excedente;
                // recorro la lista de pedidos por tramos o hasta el final
                for (int j = 0; j < PedidosXCadete && IndicePedido < pedidos.Count; j++)
                {
                    // asginacion del cadete al pedido y aumento el indice en cada iteracion
                    pedidos[IndicePedido].AsignarCadete(cadetes[i]);
                    IndicePedido++;
                }
            }

        }
        // Metodo para el infrome final de la jornada
        public void ResumenJornada(Cadeteria Cadeteria)
        {
            Console.Clear();
            Console.WriteLine("=== INFORME DE JORNADA ===\n");
            // acumulador de los pedidos enviados
            int TotalEnvios = 0;
            double Jornales = 0;
            Console.WriteLine($" {"ID", 4} | {"CADETE", 12} | {"TELEFONO", 11} | {"DIRECCION", 20} | {"ENVÍOS", 6} | {"MONTO", 7}");  /* header de la tabla */
            Console.WriteLine(new string('-', 80));
            // datos cadete por cadete
            foreach (var c in Cadeteria.Cadetes)
            {
                List<Pedido> PedidosCompletados = Cadeteria.Pedidos.Where(p => p.CadeteAsignado.Id == c.Id && p.Estado == Estados.Entregado).ToList();
                Console.Write(" "+c.InfoFila());
                Console.Write($" | {PedidosCompletados.Count, 6} | {Cadeteria.JornalACobrar(c.Id),7}\n");
                Jornales += Cadeteria.JornalACobrar(c.Id);
                TotalEnvios += PedidosCompletados.Count;   /* acumulacion de los pedidos entregados */
            }
            Console.WriteLine(new string('-', 80));
            // total de los datos de la cadeteria
            Console.WriteLine($"{"TOTAL", 3} | {"", 12} | {"", 11} | {"", 20} | {TotalEnvios,6} | ${Jornales,7}\n");
            // varibale para el promedio de envios por cadete
            double promedioEnvios = Cadeteria.Cadetes.Count > 0 ? (double)TotalEnvios / Cadeteria.Cadetes.Count : 0;
            Console.WriteLine($"PROMEDIO DE ENVÍOS POR CADETE: {promedioEnvios:F2}\n");
        }
    }
}