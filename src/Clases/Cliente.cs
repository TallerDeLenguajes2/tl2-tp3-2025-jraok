using System.Text.Json.Serialization;
using EspacioInterface;
namespace EspacioCliente
{
    public class Cliente : IVisible
    {
        [JsonPropertyName("Nombre")]
        public string Nombre { get; private set; }
        [JsonPropertyName("Telefono")]
        public string Telefono { get; private set; }
        [JsonPropertyName("Direccion")]
        public string Direccion { get; private set; }
        [JsonPropertyName("Referencia")]
        public string Referencia { get; private set; }
        [JsonConstructor]
        public Cliente(string nombre, string telefono, string direccion, string referencia){
            Nombre = nombre;
            Telefono = telefono;
            Direccion = direccion;
            Referencia = referencia;
        }
        public string InfoFila()
        {
            return $"{Nombre,20} | {Telefono,11} | {Direccion,20} | {Referencia}";
        }
        public string InfoDetallada()
        {
            return $"Nombre: {Nombre}\n" +
                    $"Número telefónico: {Telefono}\n" +
                    $"Dirección: {Direccion}\n" +
                    $"Referencia dirección: {Referencia}";
        }
    }
}