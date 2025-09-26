using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace CadeteriaApp
{
    public class AccesoADatosJSON
    {
        // Leer cadetería desde JSON
        public Cadeteria LeerCadeteria(string rutaArchivo)
        {
            if (!File.Exists(rutaArchivo))
            {
                Console.WriteLine("Archivo JSON no encontrado.");
                return new Cadeteria();
            }

            string json = File.ReadAllText(rutaArchivo);
            return JsonSerializer.Deserialize<Cadeteria>(json) ?? new Cadeteria();
        }

        // Guardar cadetería en JSON
        public void GuardarCadeteria(Cadeteria cadeteria, string rutaArchivo)
        {
            string json = JsonSerializer.Serialize(cadeteria, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(rutaArchivo, json);
        }
    }
}
