namespace RepasoWhileEj02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Contador de números positivos
            //Pedir números enteros al usuario hasta que ingrese un número negativo.
            //Al final, mostrar cuántos positivos ingresó.
            double numeroIngresado;
            int contadorPositivos = 0;

            Console.Write("ingrese un numero: ");
            numeroIngresado = double.Parse(Console.ReadLine());
            while (numeroIngresado > 0)
            {
                contadorPositivos++;
                Console.Write("ingrese un numero: ");
                numeroIngresado = double.Parse(Console.ReadLine());
            }

            Console.WriteLine($"Ud ingreseo {contadorPositivos} numeros positivos");
         


        }
    }
}
