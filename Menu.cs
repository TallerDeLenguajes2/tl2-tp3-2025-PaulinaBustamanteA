using System;

// Clase encargada de mostrar el menú y validar la opción ingresada por el usuario
public class Menu
{
    // Método que muestra el menú de opciones y devuelve la opción elegida
    public int MenuDeOpciones()
    {
        int opc;
        do
        {
            Console.WriteLine("\n\t------ MENU -------");
            Console.WriteLine("\t1: Alta pedido");
            Console.WriteLine("\t2: Asignar pedido a cadete");
            Console.WriteLine("\t3: Cambiar estado de pedido");
            Console.WriteLine("\t4: Reasignar pedido a otro cadete");
            Console.WriteLine("\t5: Generar informe");
            Console.WriteLine("\t0: Salir");
            Console.WriteLine("\t--Seleccione una opción--");

            // Leo la opción elegida
            if (!int.TryParse(Console.ReadLine(), out opc))
            {
                Console.WriteLine("Caracter incorrecto, intente nuevamente.");
            }
            else if (opc < 0 || opc > 5)
            {
                Console.WriteLine("Opción inexistente, intente nuevamente.");
            }

        } while (opc < 0 || opc > 5);

        return opc;
    }
}
