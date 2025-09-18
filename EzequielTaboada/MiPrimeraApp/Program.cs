namespace MiPrimeraApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Numerico, enteros(int) y numeros con coma(float, decimal, double), string
            string nombre;
            string edad;
            string mensaje;
            Console.Write("Ingrese su nombre: ");
            nombre = Console.ReadLine();
            Console.Write("Ingrese su edad: ");
            edad = Console.ReadLine();
            mensaje = "Hola " + nombre + " usted tiene " + edad;
            Console.WriteLine(mensaje);
            Console.WriteLine("Hola " + nombre + " usted tiene " + edad);
            Console.WriteLine("Hola {0} usted tiene {1}", nombre, edad);
            Console.WriteLine($"Hola {nombre} usted tiene {edad}");




        }


    }
}
