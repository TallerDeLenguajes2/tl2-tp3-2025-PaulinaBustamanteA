using System.Collections.Generic;
using CadeteriaApp;
public interface IAccesoADatos
{
    Cadeteria LeerCadeteria(string archivo);
    List<Cadete> LeerCadetes(string archivo);
}