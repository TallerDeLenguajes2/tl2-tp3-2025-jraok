using System.Text.Json.Serialization;
using EspacioCadete;
using EspacioCliente;
using EspacioInterface;
namespace EspacioPedido
{
    public enum Estados{
        Pendiente,
        En_Camino,
        Entregado,
    }
    public class Pedido : IVisible
    {
        [JsonPropertyName("Numero")]
        public int Numero { get; private set; }
        [JsonPropertyName("Observacion")]
        public string Observacion { get; private set; }
        [JsonPropertyName("Cliente")]
        public Cliente Cliente { get; private set; }
        [JsonPropertyName("Estado")]
        public Estados Estado { get; private set; }
        public Cadete CadeteAsignado { get; private set; }
        [JsonConstructor]
        public Pedido(int numero, string observacion, Cliente cliente, Estados estado)
        {
            Numero = numero;
            Observacion = observacion;
            Cliente = cliente;
            Estado = estado;
            CadeteAsignado = null;
        }
        public void CambiarEstado(Estados nuevoEstado){
            Estado = nuevoEstado;
        }
        public string VerDireccionCliente(){
            return Cliente.Direccion;
        }
        public string VerDatosCliente(){
            return Cliente.InfoDetallada();
        }
        public void AsignarCadete(Cadete cadete){
            if (cadete != null) CadeteAsignado = cadete;
        }
        public void LiberarPedido(){
            CadeteAsignado = null;
        }
        public string InfoFila(){
            return $"{Numero,6:D3} | {Observacion, 17} | {Cliente.Direccion,20} | {Estado,10}";
        }
        public string InfoDetallada(){
            return $"Número: {Numero}\n" +
                    $"Observación: {Observacion}\n" +
                    $"Cliente: {Cliente.Nombre}\n" +
                    $"Estado: {Estado}\n" +
                    $"Cadete Asignado: {CadeteAsignado?.Nombre ?? "Sin asignar"}";
        }
    }
}