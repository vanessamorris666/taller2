using System;

namespace taller;

public class Persona
{
    //Crear una clase llamada Persona que contenga como atributos principales: nombre, peso (kg) y altura (m).
    public string nombre { get; set; }
    public float peso { get; set; }
    public float altura { get; set; }
    //Agregar 5 atributos adicionales a la clase Persona: los que el programador desee.
    public int edad { get; set; }
    public string genero { get; set; }
    public string direccion { get; set; }
    public string telefono { get; set; }
    public string email { get; set; }

    //Incluir un constructor para inicializar los atributos. Para inicializar los atributos, los datos deben ser capturados desde la consola.
    public Persona()
    {
        this.nombre = "";
        this.peso = 0.0f;
        this.altura = 0.0f;
        this.edad = edad;
        this.genero = genero;
        this.direccion = direccion;
        this.telefono = telefono;
        this.email = email;
    }

    public string mostrarDatos()
    {
        return $"Nombre: {nombre}, Peso: {peso} kg, Altura: {altura} m, Edad: {edad}, Género: {genero}, Dirección: {direccion}, Teléfono: {telefono}, Email: {email}";
    }
}