using System;

public class Cliente
{
    // atributos privados 
    private string nombre;
    private string direccion;
    private string telefono;
    private string referencia;

    // constructor 
    public Cliente(string nombre, string direccion, string telefono, string referencia)
    {
        this.nombre = nombre;
        this.direccion = direccion;
        this.telefono = telefono;
        this.referencia = referencia;
    }

    // métodos publicos

    // muestro la dirección y referencia del cliente
    public string VerDireccion()
    {
        return $"Direccion del cliente: {direccion}\nReferencia: {referencia}";
    }

    // muestro los datos generales del cliente
    public string VerDatos()
    {
        return $"Nombre del cliente: {nombre}\nTelefono: {telefono}";
    }

    // propiedades publicas (solo lectura)
    public string Nombre { get => nombre; }
    public string Direccion { get => direccion; }
    public string Telefono { get => telefono; }
}
