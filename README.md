# Trabajo Práctico 1 - Taller de Lenguajes II (22/08/2025)

## Ejercicio 2a

### 1. ¿Cuál de estas relaciones considera que se realiza por composición y cuál por agregación?

- **Pedido–Cliente → Composición**  
  No tiene sentido en este sistema conservar al cliente si no está asociado a un pedido. Si se elimina el pedido, el cliente también deja de existir en este contexto.  

- **Cadete–Pedido → Agregación**  
  El pedido debe ser independiente del cadete para poder ser reasignado o eliminado sin perderse.  

- **Cadetería–Cadete → Agregación**  
  Los cadetes no existen únicamente dentro de la clase cadetería; pueden gestionarse como entidades independientes (se cargan desde un CSV aparte). Por eso corresponde una relación de agregación.  

---

### 2. ¿Qué métodos considera que debería tener la clase Cadetería y la clase Cadete?

**Cadetería**
- `AgregarPedido(Pedido pedido)` → registrar nuevos pedidos.  
- `AsignarPedidoACadete(int idCadete, Pedido pedido)` → asignar un pedido a un cadete.  
- `ReasignarPedido(Pedido pedido, int nuevoIdCadete)` → mover un pedido de un cadete a otro.  
- `InformeJornada()` → generar el reporte final (pedidos por cadete, total y promedio).  

**Cadete**
- `SumarPedido(Pedido pedido)` → agregar un pedido.  
- `RemoverPedido(Pedido pedido)` → quitar un pedido.  
- `ListarPedidos()` → devolver o mostrar la lista de pedidos.  
- `CantidadPedidosEntregados()` → indicar cuántos completó.  

---

### 3. Teniendo en cuenta abstracción y ocultamiento, ¿qué campos, propiedades y métodos deberían ser públicos y cuáles privados?

Como regla general:  
- **Campos**: deben ser privados y accederse mediante propiedades. Si se requiere modificar información, esto debe hacerse a través de métodos que controlen la consistencia de los datos.  
- **Métodos**: solo deben ser públicos aquellos necesarios para interactuar con la clase, ya sea para modificar su estado o realizar cálculos. El resto debe mantenerse privado para proteger la implementación interna.  

---

### 4. ¿Cómo diseñaría los constructores de cada una de las clases?

- **Cliente**: constructor con todos sus datos (Nombre, Teléfono, Dirección, Referencias).  
- **Pedido**: constructor con todos los parámetros excepto el estado, que inicia como *pendiente* (`false`).  
- **Cadete**: constructor con su información personal, pero sin inicializar la lista de pedidos (empieza vacía).  
- **Cadetería**: constructor con la información propia de la empresa (nombre, dirección, teléfono), pero sin incluir la lista de cadetes (se cargan aparte desde CSV).  

---

### 5. ¿Se le ocurre otra forma que podría haberse realizado el diseño de clases?

Una alternativa sería en la **Cadetería**, incorporando también una lista global de pedidos. De esa forma, cada pedido podría registrarse primero en la cadetería y luego asignarse a un cadete mediante su identificador. Esto permitiría una visión más centralizada de los pedidos antes de repartirlos.  