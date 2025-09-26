using System.Collections.Generic;

public class Cadete
{
    // atributos privados 
    private int id;
    private string nombre;
    private string telefono;

    // propiedades publicas 
    public int Id { get => id; }
    public string Nombre { get => nombre; }
    public string Tel { get => telefono; }

    // constructores 
    public Cadete(int id, string nombre, string telefono)
    {
        this.id = id;
        this.nombre = nombre;
        this.telefono = telefono;
    }

    public Cadete() { }

    // métodos 

    // retorno un cadete segun su id
    public Cadete RetornarCadete(int idBuscado, List<Cadete> lista)
    {
        foreach (var cad in lista)
            if (cad.Id == idBuscado) return cad;
        return null;
    }

    // recibo la cantidad de pedidos entregados y devuelve el jornal
    public int JornalACobrar(int cantidadPedidos)
    {
        return 500 * cantidadPedidos;
    }

    // muestra todos los pedidos de un cadete
    public string VerPedidosAsignados(List<Pedido> todosLosPedidos)
    {
        string resultado = $"Pedidos del Cadete: {nombre}\n";
        bool encontro = false;

        foreach (var pedido in todosLosPedidos)
        {
            if (pedido.CadeteAsignado != null && pedido.CadeteAsignado.Id == this.id)
            {
                encontro = true;
                resultado += "----\n" + pedido.VerPedido() + "\n" + pedido.VerDireccionCliente() + "\n";
            }
        }

        if (!encontro) resultado += "No tiene pedidos asignados.\n";

        return resultado;
    }

    // muestro los datos del cadete
    public string VerDatosCadete()
    {
        return $"ID: {id}\nNombre: {nombre}\nTelefono: {telefono}";
    }
}
