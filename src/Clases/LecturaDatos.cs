using EspacioCadete;
using EspacioCadeteria;
using EspacioCliente;
using EspacioPedido;
using EspacioInterface;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace EspacioDatos
{
    public class ReaderCSV : IAccesoADatos
    {
        // metodo para obtener la informacion de la cadeteria de un CSV
        public Cadeteria LeerCadeteria(string ruta, string archivo)
        {
            try
            {
                // creo el arreglo con la informacion de la cadeteria
                string[] InfoCadeteria = File.ReadAllLines(Path.Combine(ruta, archivo));

                // verifico que el csv tenga mas de una fila con los datos
                if (InfoCadeteria.Length < 2)
                    throw new InvalidOperationException("El archivo CSV está vacío o no tiene datos válidos");

                // los datos se encuentran despues de la primera linea y separados por comas
                string[] datos = InfoCadeteria[1].Split(',');

                // verifivo que el csv tenga mas de una columna necesarias para los datos de la clase
                if (datos.Length < 2)
                    throw new InvalidOperationException("El archivo CSV no tiene el formato esperado");

                // separo los datos segun su orden
                string nombre = datos[0].Trim().Trim('"');
                string telefono = datos[1].Trim().Trim('"');

                // verifico si los datos estan vacios
                if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(telefono)) throw new InvalidOperationException("Los datos estan vacíos");

                // retorno de la instancia con los datos leidos
                return new Cadeteria(nombre, telefono);
            }
            // catch con las posibles excepciones
            catch (FileNotFoundException)
            {
                throw new FileNotFoundException($"Archivo no encontrado: {Path.Combine(ruta, archivo)}");
            }
            catch (IOException ex)
            {
                throw new IOException($"Error al leer el archivo: {ex.Message}");
            }
        }

        public List<Pedido> LeerPedidos(string ruta, string archivo)
        {
            try
            {
                // arreglo con los datos de los pedidos
                string[] InfoPedidos = File.ReadAllLines(Path.Combine(ruta, archivo));

                // control de que el archivo tenga más de una fila
                if (InfoPedidos.Length < 2)
                    throw new InvalidOperationException($"El archivo CSV está vacío o no tiene datos válidos");

                // lista que se usara de retorno
                List<Pedido> pedidos = new();

                // itero segun la cantidad de pedidos en el arreglo, saltando el primer lugar con el header de los datos
                for (int i = 1; i < InfoPedidos.Length; i++)
                {
                    string[] datos = InfoPedidos[i].Split(','); /* arreglo con los datos del primer pedido separados por una coma */

                    // control de que cada fila tenga las columnas necesarias
                    if (datos.Length < 7)
                        throw new InvalidOperationException($"Línea {i + 1}: Formato incorrecto (faltan datos para pedido)");

                    // control de que el primer dato sea un entero para el ID
                    if (!int.TryParse(datos[0].Trim().Trim('"'), out int numero))
                        throw new InvalidOperationException($"Línea {i + 1}: ID del pedido no es un número válido");

                    // limpieza de los datos de las posibles comillas
                    string observacion = datos[1].Trim().Trim('"');
                    // información cliente
                    string NombreCliente = datos[2].Trim().Trim('"');
                    string TelCliente = datos[3].Trim().Trim('"');
                    string DirCliente = datos[4].Trim().Trim('"');
                    string Referencia = datos[5].Trim().Trim('"');

                    // control de que las variables no esten vacías
                    if (string.IsNullOrEmpty(NombreCliente) || string.IsNullOrEmpty(TelCliente) || string.IsNullOrEmpty(DirCliente) || string.IsNullOrEmpty(Referencia) || string.IsNullOrEmpty(observacion))
                        throw new InvalidOperationException($"Linea {i + 1}: algún dato esta vacío");

                    // instancias de cliente y pedido para la lista
                    Cliente cliente = new(NombreCliente, TelCliente, DirCliente, Referencia);
                    Pedido pedido = new(numero, observacion, cliente, Estados.Pendiente);

                    // si el estado en el csv es valido lo asigno sino por defecto será pendiente
                    if (Enum.TryParse(datos[6].Trim().Trim('"'), out Estados estado))
                        pedido.CambiarEstado(estado);

                    // agregado de la instancia a la lista
                    pedidos.Add(pedido);
                }
                return pedidos;
            }
            // catch de las ditintas excepciones
            catch (FileNotFoundException)
            {
                throw new FileNotFoundException($"Archivo no encontrado: {Path.Combine(ruta, archivo)}");
            }
            catch (IOException ex)
            {
                throw new IOException($"Erro al leer el archivo: {ex.Message}");
            }
        }

        public List<Cadete> LeerCadetes(string ruta, string archivo)
        {
            try
            {
                // lista de cadetes para retornar
                List<Cadete> cadetes = new();

                // arreglo con las filas del archivo
                string[] InfoCadetes = File.ReadAllLines(Path.Combine(ruta, archivo));

                // control de que el archivo contenga más de una fila
                if (InfoCadetes.Length < 2)
                    throw new InvalidOperationException($"El archivo no contiene los datos necesarios");

                // itero sobre el arreglo saltando el header del archivo
                for (int i = 1; i < InfoCadetes.Length; i++)
                {
                    // arreglo con la informacion de cada fila separados por una coma
                    string[] datos = InfoCadetes[i].Split(',');
                    // control de que cada linea posea los datos necesarios
                    if (datos.Length < 4)
                        throw new InvalidOperationException($"Linea {i + 1}: faltan datos en para el cadete");

                    // control de que el primer dato corresponda a un entero
                    if (!int.TryParse(datos[0].Trim().Trim('"'), out int IdCadete))
                        throw new InvalidOperationException($"Linea {i + 1}: el id no corresponde a un entero");

                    // separacion, limpieza de los datos (espacios vacios y comillas)
                    string NombreCadede = datos[1].Trim().Trim('"');
                    string DirCadete = datos[2].Trim().Trim('"');
                    string TelCadete = datos[3].Trim().Trim('"');

                    // control de que alguno de los datos esté vacio
                    if (string.IsNullOrEmpty(NombreCadede) || string.IsNullOrEmpty(TelCadete) || string.IsNullOrEmpty(DirCadete))
                        throw new InvalidOperationException($"Linea {i + 1}: exite un campo vacio");

                    // nueva instancia con los datos
                    Cadete cadete = new(IdCadete, NombreCadede, TelCadete, DirCadete);
                    cadetes.Add(cadete);    /* agrego la instancia a la lista */
                }
                return cadetes;
            }
            // catch de las ditintas excepciones
            catch (FileNotFoundException)
            {
                throw new FileNotFoundException($"Archivo no encontrado: {Path.Combine(ruta, archivo)}");
            }
            catch (IOException ex)
            {
                throw new IOException($"Erro al leer el archivo: {ex.Message}");
            }
        }
    }
    public class ReaderJSON : IAccesoADatos
    {
        // variable local para las configuraciones de lectura escritura de archivos JSON
        private readonly JsonSerializerOptions config;
        // constructor para que la clase incie con las configuraciones necesarias
        public ReaderJSON()
        {
            config = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }
        // metodo generico para deserializar un json
        private T DeserializarJson<T>(string rutaCompleta) where T : class
        {
            string Json = File.ReadAllText(rutaCompleta);
            if (string.IsNullOrWhiteSpace(Json))
            {
                throw new InvalidOperationException($"Archivo vacío : {rutaCompleta}");
            }
            return JsonSerializer.Deserialize<T>(Json, config) ?? throw new InvalidOperationException($"Archivo de formato invalido o null: {rutaCompleta}");
        }

        // metodo para leer un Json y deserializarlo en una instancia de cadeteria
        public Cadeteria LeerCadeteria(string ruta, string archivo)
        {
            try
            {
                string rutaCompleta = Path.Combine(ruta, archivo);
                // deserialzacion del json en una instancia cadeteria
                Cadeteria cadeteria = DeserializarJson<Cadeteria>(rutaCompleta);
                return cadeteria;
            }
            catch (FileNotFoundException) /* catch en caso de no encontrar el archivo */
            {
                throw new FileNotFoundException($"Archivo no encontrado: {Path.Combine(ruta, archivo)}");
            }
            catch (JsonException ex) /* catch en caso de tener un error en el formato */
            {
                throw new InvalidOperationException($"Error en formato JSON: {ex.Message}");
            }
        }
        // metodo para leer un Json y deserializarlo en una lista de cadetes
        public List<Cadete> LeerCadetes(string ruta, string archivo)
        {
            try
            {
                string rutaCompleta = Path.Combine(ruta, archivo);
                // deserializacion del json en una lista de cadetes
                List<Cadete> cadetes = DeserializarJson<List<Cadete>>(rutaCompleta);
                return cadetes;
            }
            catch (FileNotFoundException) /* catch en caso de no encontrar el archivo */
            {
                throw new FileNotFoundException($"Archivo no encontrado: {Path.Combine(ruta, archivo)}");
            }
            catch (JsonException ex) /* catch en caso de tener un error en el formato */
            {
                throw new InvalidOperationException($"Error en formato JSON: {ex.Message}");
            }
        }
        // metodo para leer un Json y deserializarlo en una lista de pedidos
        public List<Pedido> LeerPedidos(string ruta, string archivo)
        {
            try
            {
                string rutaCompleta = Path.Combine(ruta, archivo);
                // deserializacion del Json en una lista de pedidos
                List<Pedido> pedidos = DeserializarJson<List<Pedido>>(rutaCompleta);
                return pedidos;
            }
            catch (FileNotFoundException) /* catch en caso de no encontrar el archivo */
            {
                throw new FileNotFoundException($"Archivo no encontrado: {Path.Combine(ruta, archivo)}");
            }
            catch (JsonException ex) /* catch en caso de tener un error en el formato */
            {
                throw new InvalidOperationException($"Error en formato JSON: {ex.Message}");
            }
        }
    }
}