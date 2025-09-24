using taller;

internal class Program
{
    private static void Main(string[] args)
    {
        Persona p = new Persona();
        Console.WriteLine("¡Bienvenido a la calculadora IMC!");
        System.Console.WriteLine("Ingrese sus datos personales:");
        System.Console.WriteLine("Nombre: ");
        p.nombre = Console.ReadLine();
        System.Console.WriteLine("Peso (kg): ");
        p.peso = int.Parse(Console.ReadLine());
        System.Console.WriteLine("Altura (m): ");
        p.altura = float.Parse(Console.ReadLine());
        System.Console.WriteLine("Edad: ");
        p.edad = int.Parse(Console.ReadLine());
        System.Console.WriteLine("Género: ");
        p.genero = Console.ReadLine();
        System.Console.WriteLine("Dirección: ");
        p.direccion = Console.ReadLine();
        System.Console.WriteLine("Teléfono: ");
        p.telefono = Console.ReadLine();
        System.Console.WriteLine("Email: ");
        p.email = Console.ReadLine();

        System.Console.WriteLine("Tus datos son: " + p.mostrarDatos())
    }
}