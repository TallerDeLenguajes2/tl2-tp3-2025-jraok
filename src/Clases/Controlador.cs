namespace EspacioControl
{
    // Clase estatica para el control de datos
    public static class Control
    {
        // metodo para controlar el ingreso de datos por teclado
        public static string IngresarDato(string mensaje)
        {
            do
            {
                Console.Write(mensaje);
                string input = Console.ReadLine();
                // control de que no sea solo espacios en blanco o vacio
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("--EL DATO NO PUEDE ESTAR VACIO---"); /* mensaje de error */
                    continue;
                }
                return input;
            } while (true);
        }
        // metodo para controlar que una entrada sea un telefono
        public static string IngresarTelefono()
        {
            do
            {
                string numero = IngresarDato("Teléfono del cliente: ");     /* instancia de la entrada por teclado */
                // control de la entrada, longitud de 10 y todos digitos
                if (numero.Length == 10 && numero.All(char.IsDigit))
                {
                    // agrego un gion para separar el codigo de area
                    return string.Concat(numero.AsSpan(0, 3), "-", numero.AsSpan(3));
                }
                Console.WriteLine("---NUMERO O INVALIDO REINGRESE---"); /* mensaje de error */
            } while (true);
        }
        // metodo para verificar que un id este en una lista y que sea entero
        public static (bool? valido, int Id) IdEnLista<T>(List<T> lista, string entrada, int señal, Func<T, int> obtenerID)
        {
            // retorno de false y 0 en caso de no ser un string
            if (!int.TryParse(entrada, out int id)) return (false, 0);
            // retorno de null y 0 en caso de ser cancelado
            if (id == señal) return (null, 0);
            if (lista.Any(item => obtenerID(item) == id))   /* control de que exista un elemento con ese ID */
            {
                // retorno de true y el id en caso de que si se encuentre
                return (true, id);
            }
            // retorno en de false y 0 en caso de no hallar un elemento en la lista
            return (false, 0);
        }
    }
}