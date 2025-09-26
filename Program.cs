using EspacioCadete;
using EspacioCadeteria;
using EspacioControl;
using EspacioPedido;
using EspacioVista;
using EspacioGestor;
class Program
{
    static void Main()
    {
        // instancia para la clase gestor
        Gestor gestor = new();

        // instancia para leer la tecla presionada
        ConsoleKeyInfo tecla;
        // primer menu para elegir la fuente de datos
        do
        {
            InterfazUsuario.MenuDeCarga();
            // lectura de la tecla seleccionada
            tecla = Console.ReadKey(true);

            // control para salir del bucle
            if (tecla.Key == ConsoleKey.D1 || tecla.Key == ConsoleKey.D2 || tecla.Key == ConsoleKey.Escape) break;
            Console.WriteLine("OPCION INVALIDA, REINGRESE");    /* mensaje de error */
            Thread.Sleep(1000);
        } while (true);

        // secuencia de escape en caso de que se aprete ESC
        if (tecla.Key == ConsoleKey.Escape) return;

        // instancias necesarias para el manejo de datos
        Cadeteria Cadeteria = new();
        List<Pedido> PedidosTomados = new();

        // segun la opcion seleccionada cargo los datos desde CSV o JSON
        if (tecla.Key == ConsoleKey.D1)
        {
            // ruta a los archivos con la informacion
            string path = "src/Json/";
            Cadeteria = gestor.LoadFromJSON(path, "InfoCadeteria.json", "InfoCadetes.json", "InfoPedidos.json");
        }

        if (tecla.Key == ConsoleKey.D2)
        {
            // ruta a los archivos con la informacion
            string path = "src/Csv/";
            Cadeteria = gestor.LoadFromCSV(path, "InfoCadeteria.csv", "InfoCadetes.csv", "InfoPedidos.csv");
        }

        // variable para controlar la salida del menú
        bool salir = false;
        // bucle de menu principal
        do
        {
            // menu principal
            InterfazUsuario.MenuPrincipal();
            // variables de entrada para el menu y el manejo de funcionalidades
            string input = Control.IngresarDato("\nSeleccione una opcion: ");
            string Entrada = "";
            bool? existe; /* usada para verificar la existencia de un id en una lista */

            switch (input)
            {
                case "1":
                    PedidosTomados.Add(gestor.TomarPedido());
                    Console.WriteLine("\n--- PEDIDO TOMADO ----");
                    Thread.Sleep(1300); /* pausa */
                    break;
                case "2":
                    // variables para verificar que exista cada id en las listas y para guardarlos
                    int IdPed, IdCad, IdEst;
                    // bucle para seleccionar un pedido de la lista
                    do
                    {
                        Console.Clear();
                        // impresion de la tabla con los pedidos sin asignar
                        Console.WriteLine($"\t=== PEDIDOS SIN ASIGNAR ===");
                        // control de que la lista tenga algun pedido
                        if (PedidosTomados.Count == 0)
                        {
                            Console.WriteLine("SIN PEDIDDOS LIBRES");
                            IdPed = 0;  /* se usara para salir del case */
                            Thread.Sleep(1000);
                            break;
                        }
                        InterfazUsuario.VerTablaPedidos(PedidosTomados, $"{"NUMERO",6} | {"OBSERVACION",17} | {"DIRECCION",20} | {"ESTADO",10}");
                        // instancia para ingresar un id de la lista
                        Entrada = Control.IngresarDato("\nSeleccione el pedido (ID / 0 = CANCELAR): ");
                        // asignacion de la funcion de verificar si el id existe en la lista y el propio id
                        (existe, IdPed) = Control.IdEnLista(PedidosTomados, Entrada, 0, p => p.Numero);
                        // si la operacion se canceló o completó salgo de todo el bucle
                        if (existe == null || existe == true) break;
                        Console.WriteLine("ID INEXISTENTE, REINGRESE"); /* mensaje de error */
                        Thread.Sleep(1000);
                    } while (true);

                    // si el id es 0 entonces se canceló la operación y salgo del case
                    if (IdPed == 0) break;

                    // bucle para la seleccion de un cadete
                    do
                    {
                        Console.Clear();
                        // impresion de la tabla de cadetes
                        Console.WriteLine($"\n\t=== LISTA DE CADETES DISPONIBLES ===");
                        InterfazUsuario.VerTablaCadetes(Cadeteria.Cadetes, $"{"ID",4} | {"NOMBRE",12} | {"DIRECCION",20} | {"TELEFONO",12}");
                        // instancia para ingresar un id de la lista
                        Entrada = Control.IngresarDato("\nSeleccione el cadete (ID / 0 = CANCELAR): ");
                        // asignacion de la funcion de verificar si el id existe en la lista y el propio id
                        (existe, IdCad) = Control.IdEnLista(Cadeteria.Cadetes, Entrada, 0, c => c.Id);
                        // si la operacion se canceló salgo de todo el case, si la operacion es exitosa salgo de este bucle
                        if (existe == null || existe == true) break;
                        Console.WriteLine("ID INEXISTENTE, REINGRESE");
                        Thread.Sleep(1000);
                    } while (true);
                    // si el id del cadete es 0 entoces se cancelo la operacion y salgo del case
                    if (IdCad == 0) break;
                    // lo ingreso en la lista de pedidos
                    Cadeteria.AgregarPedido(PedidosTomados.FirstOrDefault(p => p.Numero == IdPed));
                    // le asigno el cadete que se eligio
                    Cadeteria.AsignarCadeteAPedido(IdCad, IdPed);
                    // lo remuevo de la lista de pedidos sin asignar
                    PedidosTomados.Remove(PedidosTomados.FirstOrDefault(p => p.Numero == IdPed));
                    Thread.Sleep(1300);
                    break;
                case "3":
                    do
                    {
                        // lista de los pedidos ya asignados que se pueden cambiar de estado
                        Console.WriteLine($"\n\t=== LISTA TOTAL DE PEDIDOS ===");
                        InterfazUsuario.VerTablaPedidos(Cadeteria.Pedidos, $"{"NUMERO",-6} | {"OBSERVACION",17} | {"DIRECCION",-20} | {"ESTADO",-10}");
                        // variable para el id elegido
                        Entrada = Control.IngresarDato("\nSeleccione el pedido (ID / 0 = CANCELAR): ");
                        // control de que exista en la lisa de pedidos
                        (existe, IdPed) = Control.IdEnLista(Cadeteria.Pedidos, Entrada, 0, p => p.Numero);
                        // en caso de cancelar o completar la operacion salgo del bucle
                        if (existe == null || existe == true) break;
                        Console.WriteLine("ID INEXISTENTE, REINGRESE");    /* mensaje de error */
                    } while (true);
                    // si el id es 0 entonces la operacion se cancelo y salgo del case
                    if (IdPed == 0) break;
                    do
                    {
                        Console.WriteLine("\t===ESTADOS POSIBLES===");
                        foreach (var estado in Enum.GetValues<Estados>())
                        {
                            Console.WriteLine($"{1 + (int)estado}- {estado}");
                        }
                        Entrada = Control.IngresarDato("\nSeleccione el estado (INDICE / 0 = CANCELAR): ");
                        // control de la entrada, si es entero desde 0 hasta el numero de estados del enum salgo
                        if (int.TryParse(Entrada, out IdEst) && IdEst >= 0 && IdEst <= Enum.GetValues<Estados>().Length) break;

                        Console.WriteLine("ENTRADA NO VALIDA, REINGRESE");  /* mensaje de error */
                    } while (true);
                    // en caso de que sea 0 se cancelo la operacion
                    if (IdEst == 0) break;
                    // tomo el pedido con el id correspondiente y le cambio el estado con el elemento correspondiente al arreglo
                    Cadeteria.Pedidos.FirstOrDefault(p => p.Numero == IdPed).CambiarEstado(Enum.GetValues<Estados>()[IdEst - 1]);
                    Console.WriteLine("ESTADO CAMBIADO...");
                    Thread.Sleep(1300); /* pausa */
                    break;

                case "4":
                    do
                    {
                        Console.WriteLine($"\n\t=== LISTA DE CADETES ===");
                        InterfazUsuario.VerTablaCadetes(Cadeteria.Cadetes, $"{"ID",4} | {"NOMBRE",12} | {"TELEFONO",11} | {"DIRECCION",20}");
                        // instancia para ingresar un id de la lista
                        Entrada = Control.IngresarDato("\nSeleccione el cadete para buscar el pedido (ID / 0 = CANCELAR): ");
                        // asignacion de la funcion de verificar si el id existe en la lista y el propio id
                        (existe, IdCad) = Control.IdEnLista(Cadeteria.Cadetes, Entrada, 0, c => c.Id);
                        // si la operacion se canceló o completó salgo del bucle
                        if (existe == null || existe == true) break;
                        Console.WriteLine("ID INEXISTENTE, REINGRESE");
                        Thread.Sleep(1000);
                    } while (true);
                    // si el id del cadete es 0 entoces se cancelo la operacion y salgo del case
                    if (IdCad == 0) break;
                    // instancia del cadete buscado
                    Cadete Buscado = Cadeteria.Cadetes.FirstOrDefault(c => c.Id == IdCad);
                    // lista de pedidos a cargo del cadete
                    List<Pedido> PedidosDelCadete = Cadeteria.Pedidos.Where(p => p.CadeteAsignado.Id == IdCad).ToList();
                    // bucle para seleccionar el segundo cadete
                    do
                    {
                        Console.WriteLine($"\t=== PEDIDOS DEL CADETE {Buscado.Nombre.ToUpper()}===");
                        InterfazUsuario.VerTablaPedidos(PedidosDelCadete, $"{"NUMERO",6} | {"OBSERVACION",17} | {"DIRECCION",20} | {"ESTADO",-10}");
                        // instancia para ingresar un id de la lista
                        Entrada = Control.IngresarDato("\nSeleccione el pedido (ID / 0 = CANCELAR): ");
                        // asignacion de la funcion de verificar si el id existe en la lista y el propio id
                        (existe, IdPed) = Control.IdEnLista(PedidosDelCadete, Entrada, 0, p => p.Numero);
                        // si la operacion se canceló o completó salgo de todo el bucle
                        if (existe == null || existe == true) break;
                        Console.WriteLine("ID INVALIDO, REINGRESE"); /* mensaje de error */
                    } while (true);
                    if (IdPed == 0) break;  /* si el ID es 0 la operacion se canceló y salgo del case */
                    do
                    {
                        Console.Clear();
                        Console.WriteLine($"\n\t=== LISTA DE CADETES ===");
                        InterfazUsuario.VerTablaCadetes(Cadeteria.Cadetes, $"{"ID",4} | {"NOMBRE",12} | {"TELEFONO",11} | {"DIRECCION",20}");
                        // instancia para ingresar un id de la lista
                        Entrada = Control.IngresarDato("\nSeleccione el cadete que recibe el pedido (ID / 0 = CANCELAR): ");
                        // asignacion de la funcion de verificar si el id existe en la lista y el propio id
                        (existe, IdCad) = Control.IdEnLista(Cadeteria.Cadetes, Entrada, 0, c => c.Id);
                        // si la operacion se canceló o completó salgo del bucle, además el ID no debe ser del mismo cadete
                        if (existe == null || existe == true && IdCad != Buscado.Id) break;
                        Console.WriteLine("ID INVALIDO, REINGRESE");
                        Thread.Sleep(1000);
                    } while (true);
                    // control para salir del case
                    if (IdCad == 0) break;
                    // asigno el cadete al pedido
                    Cadeteria.AsignarCadeteAPedido(IdCad, IdPed);
                    Console.WriteLine($"REASIGNACION COMPLETA...");
                    Thread.Sleep(1000);
                    break;
                case "5":
                    Console.WriteLine("TERMINANDO LA JORNADA.... ");    /* mensaje de finalizacion */
                    Thread.Sleep(1300); /* pausa */
                    salir = true;   /* cambio de la variable para salir del bucle */
                    Console.Clear();
                    break;
                default:
                    Console.WriteLine("OPCION NO VALIDA");
                    break;
            }
        } while (!salir);
        gestor.ResumenJornada(Cadeteria);
    }
}