using EspacioInterface;
using System.Text.Json.Serialization;
namespace EspacioCadete
{
    public class Cadete : IVisible
    {
        [JsonPropertyName("IdCadete")]
        public int Id { get; private set; }
        [JsonPropertyName("Nombre")]
        public string Nombre { get; private set; }
        [JsonPropertyName("Direccion")]
        public string Direccion { get; private set; }
        [JsonPropertyName("Telefono")]
        public string Telefono { get; private set; }
        [JsonConstructor]
        public Cadete(int id, string nombre, string direccion, string telefono)
        {
            Id = id;
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
        }
        public string InfoFila()
        {
            return $"{Id,4:D3} | {Nombre,12} | {Telefono,11} | {Direccion,20}";
        }
        public string InfoDetallada()
        {
            return $"ID: {Id}\n" +
                    $"Nombre: {Nombre}\n" +
                    $"Teléfono: {Telefono}\n" +
                    $"Dirección: {Direccion}\n";
        }
    }
}