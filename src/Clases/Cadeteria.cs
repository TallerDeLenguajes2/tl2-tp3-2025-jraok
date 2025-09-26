using System.Text.Json.Serialization;
using EspacioCadete;
using EspacioPedido;
namespace EspacioCadeteria
{
    public class Cadeteria
    {
        private readonly int PEDIDO_ENTREGADO = 500;
        [JsonPropertyName("Nombre")] 
        public string Nombre { get; private set; }
        [JsonPropertyName("Telefono")] 
        public string Telefono { get; private set; }
        public List<Cadete> Cadetes { get; private set; }
        public List<Pedido> Pedidos { get; private set; }
        [JsonConstructor]
        public Cadeteria(string nombre, string telefono)
        {
            Nombre = nombre.ToUpper();
            Telefono = telefono;
            Cadetes = new();
            Pedidos = new();
        }
        public Cadeteria() { }
        public void AgregarCadete(Cadete cadete){
            if (cadete != null) Cadetes.Add(cadete);
        }
        public void AgregarCadete(List<Cadete> Cadetes){
            if (Cadetes.Count > 0) this.Cadetes.AddRange(Cadetes);
        }
        public Cadete BuscarCadete(int id){
            return Cadetes.FirstOrDefault(c => c.Id == id);
        }
        public void AgregarPedido(List<Pedido> pedido){
            if (pedido != null) Pedidos.AddRange(pedido);
        }
        public void AgregarPedido(Pedido pedido){
            if (pedido != null) Pedidos.Add(pedido);
        }
        public double JornalACobrar(int IdCadete){
            int entregados = Pedidos.Where(p => p.CadeteAsignado.Id == IdCadete && p.Estado == Estados.Entregado).ToList().Count;
            return entregados * PEDIDO_ENTREGADO;
        }
        public bool AsignarCadeteAPedido(int IdC, int IdP){
            Pedido pedidoBuscado = Pedidos.FirstOrDefault(p => p.Numero == IdP);
            Cadete cadeteBuscado = BuscarCadete(IdC);
            if (pedidoBuscado != null && cadeteBuscado != null)
            {
                pedidoBuscado.AsignarCadete(cadeteBuscado);
                return true;
            }   
            return false;
        }
    }
}