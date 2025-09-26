using EspacioCadete;
using EspacioCadeteria;
using EspacioPedido;

namespace EspacioInterface
{
    public interface IVisible
    {
        string InfoFila();
        string InfoDetallada();
    }
    public interface IAccesoADatos
    {
        List<Pedido> LeerPedidos(string path, string archivo);
        List<Cadete> LeerCadetes(string path, string archivo);
        Cadeteria LeerCadeteria(string path, string archivo);
    }
}