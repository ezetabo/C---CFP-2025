namespace RepasoForEj01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Suma de pares hasta N
            //Pedir un número entero N y mostrar la suma de todos los números pares desde 1 hasta N.
            int numeroIngresado;
            int suma = 0;

            Console.Write("Ingrese un numero entero: ");
            numeroIngresado = int.Parse(Console.ReadLine());

            for (int i = 0; i < numeroIngresado; i += 2)
            {              
                suma += i;

            }
            Console.WriteLine($"La suma de todos los numeros pares desde 1 hasta {numeroIngresado} es: {suma}");

        }

    }
}
