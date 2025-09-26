using System;
using System.Collections.Generic;
using CadeteriaApp;

namespace CadeteriaApp
{
    // Clase principal de la aplicación, controla la interacción con el usuario
    class Program
    {
        static void Main()
        {
            Cadeteria cadeteria; // instancia de la cadetería
            int tipo; // tipo de fuente de datos (CSV o JSON)

            // Selección de fuente de datos
            Console.WriteLine("Seleccione tipo de fuente de datos:");
            Console.WriteLine("1) CSV");
            Console.WriteLine("2) JSON");
            while (!int.TryParse(Console.ReadLine(), out tipo) || (tipo != 1 && tipo != 2))
            {
                Console.WriteLine("Opción incorrecta. Ingrese 1 para CSV o 2 para JSON:");
            }

            // Cargar datos según elección
            if (tipo == 1)
            {
                var archivoCSV = new AccesoADatosCSV();
                cadeteria = archivoCSV.LeerCadeteria("cadeteria.csv");
            }
            else
            {
                var archivoJSON = new AccesoADatosJSON();
                cadeteria = archivoJSON.LeerCadeteria("cadeteria.json");
            }

            // Lista de pedidos sin asignar
            var listaPedidosSinAsignar = new List<Pedido>();

            // Instancia de menú
            var menu = new Menu();
            int opc;

            // Bucle principal del menú
            do
            {
                opc = menu.MenuDeOpciones();
                switch (opc)
                {
                    case 0:
                        // Salir
                        Console.Clear();
                        Console.WriteLine("Gracias por usar el programa.");
                        Console.WriteLine("Presione cualquier tecla para salir...");
                        Console.ReadKey();
                        break;

                    case 1:
                        // Alta pedido: crea un nuevo pedido
                        Console.WriteLine("Ingrese producto a pedir:");
                        string observacion = Console.ReadLine();

                        Console.WriteLine("Ingrese nombre del cliente:");
                        string nombre = Console.ReadLine();

                        Console.WriteLine("Ingrese direccion del cliente:");
                        string direccion = Console.ReadLine();

                        Console.WriteLine("Ingrese referencia sobre su casa:");
                        string referencia = Console.ReadLine();

                        Console.WriteLine("Ingrese número de teléfono:");
                        string tel = Console.ReadLine();

                        // Crear el pedido usando método de la clase Pedido
                        var pedidoNuevo = Pedido.AltaPedido(
                            cadeteria.ListaPedidos.Count + 1,
                            observacion,
                            nombre,
                            direccion,
                            referencia,
                            tel
                        );

                        cadeteria.AgregarPedido(pedidoNuevo);
                        listaPedidosSinAsignar.Add(pedidoNuevo);

                        Console.WriteLine("Pedido creado con éxito.");
                        break;

                    case 2:
                        // Asignar pedido a cadete
                        if (listaPedidosSinAsignar.Count > 0)
                        {
                            Console.WriteLine("Seleccione el pedido:");
                            for (int i = 0; i < listaPedidosSinAsignar.Count; i++)
                                Console.WriteLine($"{i + 1}) Pedido N° {listaPedidosSinAsignar[i].Numero}");

                            int numPedido = LeerEntero("Ingrese el número de pedido:");
                            var pedidoAsignar = listaPedidosSinAsignar[numPedido - 1];

                            Console.WriteLine("Seleccione un cadete:");
                            for (int i = 0; i < cadeteria.ListaCadetes.Count; i++)
                                Console.WriteLine($"{i + 1}) {cadeteria.ListaCadetes[i].Nombre}");

                            int idCad = LeerEntero("Ingrese el número del cadete:");
                            var cadeteAsignar = cadeteria.ListaCadetes[idCad - 1];

                            string resultado = cadeteria.AsignarCadeteAPedido(cadeteAsignar.Id, pedidoAsignar.Numero);
                            Console.WriteLine(resultado);

                            listaPedidosSinAsignar.Remove(pedidoAsignar);
                        }
                        else
                        {
                            Console.WriteLine("No hay pedidos pendientes de asignar.");
                        }
                        break;

                    case 3:
                        // Cambiar estado de pedido
                        int nroPedidoEstado = LeerEntero("Ingrese número de pedido a cambiar de estado:");
                        string resEstado = cadeteria.CambiarEstadoPedido(nroPedidoEstado);
                        Console.WriteLine(resEstado);
                        break;

                    case 4:
                        // Reasignar pedido a otro cadete
                        int nroPedidoReasignar = LeerEntero("Ingrese número de pedido a reasignar:");
                        int idNuevoCadete = LeerEntero("Ingrese ID del nuevo cadete:");
                        string reasignarRes = cadeteria.ReasignarPedido(nroPedidoReasignar, idNuevoCadete);
                        Console.WriteLine(reasignarRes);
                        break;

                    case 5:
                        // Generar informe de la cadetería
                        string informe = cadeteria.GenerarInforme();
                        Console.WriteLine(informe);
                        break;

                    default:
                        Console.WriteLine("Opción incorrecta.");
                        break;
                }

            } while (opc != 0);
        }

        // Método auxiliar para leer enteros de forma segura
        private static int LeerEntero(string mensaje)
        {
            int valor;
            Console.WriteLine(mensaje);
            while (!int.TryParse(Console.ReadLine(), out valor))
            {
                Console.WriteLine("Valor incorrecto, intente nuevamente:");
            }
            return valor;
        }
    }
}
