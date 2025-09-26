using System.Collections.Generic;

public class Pedido
{
    // atributos privados 
    private int numero;
    private string observacion;
    private string estado;
    private Cliente cliente;
    private Cadete cadete;

    // propiedades publicas 
    public int Numero { get => numero; }
    public string Observacion { get => observacion; }
    public string Estado { get => estado; set => estado = value; }
    public Cadete CadeteAsignado { get => cadete; set => cadete = value; }

    // constructores 
    public Pedido(int num, string obs, Cliente cliente)
    {
        numero = num;
        observacion = obs;
        estado = "pendiente";
        this.cliente = cliente;
        cadete = null;
    }

    public Pedido() { }

    // métodos 

    // muestro los datos del pedido
    public string VerPedido()
    {
        string info = $"Pedido N°: {numero} | Estado: {estado}\n";
        info += $"Observacion: {observacion}\n";
        info += cadete != null ? $"Asignado a: {cadete.Nombre}" : "Sin Asignar";
        return info;
    }

    // muestro la direccion del cliente asociada al pedido
    public string VerDireccionCliente()
    {
        return cliente.VerDireccion();
    }

    // muestro los datos del cliente
    public string VerDatosCliente()
    {
        return cliente.VerDatos();
    }

    // cambio el estado del pedido de pendiente a entregado o viceversa
    public void CambiarDeEstado()
    {
        if (estado == "pendiente") estado = "entregado";
        else estado = "pendiente";
    }

    // creo un pedido nuevo
    public static Pedido AltaPedido(int num, string obs, string nombre, string direccion, string referencia, string tel)
    {
        Cliente cliente = new Cliente(nombre, direccion, tel, referencia);
        return new Pedido(num, obs, cliente);
    }

    // retorna un pedido según el número
    public Pedido RetornarPedido(List<Pedido> pedidos, int numero)
    {
        foreach (var pedido in pedidos)
            if (pedido.numero == numero) return pedido;
        return null;
    }
}
