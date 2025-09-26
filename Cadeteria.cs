using System.Collections.Generic;

namespace CadeteriaApp
{
    public class Cadeteria
    {
        // atributos privados
        private string nombre;
        private string telefono;
        private List<Cadete> listaCadetes;
        private List<Pedido> listaPedidos;

        // propiedades publicas
        public string Nombre { get => nombre; }
        public string Telefono { get => telefono; }
        public List<Cadete> ListaCadetes { get => listaCadetes; }
        public List<Pedido> ListaPedidos { get => listaPedidos; }

        // constructores
        public Cadeteria()
        {
            listaCadetes = new List<Cadete>();
            listaPedidos = new List<Pedido>();
        }

        public Cadeteria(string nombre, string telefono, List<Cadete> cadetes)
        {
            this.nombre = nombre;
            this.telefono = telefono;
            this.listaCadetes = cadetes;
            this.listaPedidos = new List<Pedido>();
        }

        // métodos 

        // Agregar pedido a la lista general
        public void AgregarPedido(Pedido nuevo)
        {
            listaPedidos.Add(nuevo);
        }

        // Asignar un pedido a un cadete
        public string AsignarCadeteAPedido(int idCadete, int numeroPedido)
        {
            Cadete cad = listaCadetes.Find(c => c.Id == idCadete);
            Pedido ped = listaPedidos.Find(p => p.Numero == numeroPedido);

            if (cad != null && ped != null)
            {
                ped.CadeteAsignado = cad;
                return $"Pedido {ped.Numero} asignado al cadete {cad.Nombre}";
            }
            else return "Cadete o pedido no encontrado.";
        }

        // Cambiar el estado de un pedido
        public string CambiarEstadoPedido(int numeroPedido)
        {
            Pedido ped = listaPedidos.Find(p => p.Numero == numeroPedido);
            if (ped != null)
            {
                ped.CambiarDeEstado();
                return $"Estado del pedido {numeroPedido} cambiado a {ped.Estado}";
            }
            else return "Pedido no encontrado.";
        }

        // Calcular jornal de un cadete
        public int JornalACobrar(int idCadete)
        {
            Cadete cad = listaCadetes.Find(c => c.Id == idCadete);
            if (cad == null) return 0;

            int entregados = 0;
            foreach (var p in listaPedidos)
                if (p.CadeteAsignado == cad && p.Estado == "entregado")
                    entregados++;

            return cad.JornalACobrar(entregados);
        }

        // Generar informe de todos los cadetes
        public string GenerarInforme()
        {
            string informe = "\n--- Informe de la Cadetería ---\n\n";

            int totalPedidos = listaPedidos.Count;
            int totalEntregados = 0;
            int totalMonto = 0;

            foreach (Cadete cadete in listaCadetes)
            {
                int entregados = 0;
                foreach (Pedido pedido in listaPedidos)
                    if (pedido.CadeteAsignado == cadete && pedido.Estado == "entregado")
                        entregados++;

                int monto = cadete.JornalACobrar(entregados);
                totalEntregados += entregados;
                totalMonto += monto;

                informe += $"Cadete: {cadete.Nombre}\n";
                informe += $"Pedidos entregados: {entregados}\n";
                informe += $"Monto a pagar: ${monto}\n\n";
            }

            informe += $"Total pedidos: {totalPedidos}\n";
            informe += $"Total entregados: {totalEntregados}\n";
            informe += $"Monto total a pagar: ${totalMonto}\n";

            return informe;
        }

        // Reasignar pedido a otro cadete
        public string ReasignarPedido(int numeroPedido, int idNuevoCadete)
        {
            Pedido pedido = listaPedidos.Find(p => p.Numero == numeroPedido);
            Cadete cad = listaCadetes.Find(c => c.Id == idNuevoCadete);

            if (pedido != null && cad != null)
            {
                pedido.CadeteAsignado = cad;
                return $"Pedido {numeroPedido} reasignado al cadete {cad.Nombre}";
            }
            else return "No se pudo reasignar el pedido.";
        }
    }
}
