using System;
using System.Collections.Generic;
using System.IO;

namespace CadeteriaApp
{
    public class AccesoADatosCSV
    {
        public Cadeteria LeerCadeteria(string archivo)
        {
            string ruta = "archivos/" + archivo;
            var listaCadetes = LeerCadetes("cadetes.cvs");

            using (var lector = new StreamReader(ruta))
            {
                lector.ReadLine(); // salto encabezado
                string linea = lector.ReadLine();
                if (linea != null)
                {
                    var items = linea.Split(',');
                    return new Cadeteria(items[0], items[1], listaCadetes);
                }
            }
            return new Cadeteria(); // cadetería vacía si no hay archivo
        }

        public List<Cadete> LeerCadetes(string archivo)
        {
            string ruta = "archivos/" + archivo;
            var listaCadetes = new List<Cadete>();

            using (var lector = new StreamReader(ruta))
            {
                lector.ReadLine(); // salto encabezado
                string linea;
                while ((linea = lector.ReadLine()) != null)
                {
                    var items = linea.Split(',');
                    int id = int.Parse(items[0]);
                    string nombre = items[1];
                    string tel = items[2];
                    listaCadetes.Add(new Cadete(id, nombre, tel, new List<Pedido>()));
                }
            }
            return listaCadetes;
        }
    }
}
