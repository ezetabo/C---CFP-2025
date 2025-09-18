namespace RepasoDoWhileEj01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Generar un número aleatorio entre 1 y 50.
            // El usuario debe adivinarlo ingresando valores.
            //Si el número ingresado es mayor → mostrar "Demasiado alto".
            //Si es menor → mostrar "Demasiado bajo".
            //Repetir hasta que lo adivine y mostrar la cantidad de intentos.
            int numeroRandom;
            int numeroIngresado;

            Random generadorDeNumeroAleatorio = new Random();
            numeroRandom = generadorDeNumeroAleatorio.Next(1, 51);
            //Console.WriteLine($"         ***{numeroRandom}*** ");
            do
            {
                Console.Write("Adivine el numero secreto: ");
                numeroIngresado = int.Parse(Console.ReadLine());
                if (numeroIngresado > numeroRandom)
                {
                    Console.WriteLine("Su numero es Demasiado alto");
                }
                else if (numeroIngresado < numeroRandom)
                {
                    Console.WriteLine("Su numero es Demasiado bajo");
                }


            } while (numeroIngresado != numeroRandom);


            Console.WriteLine("Felicidades acertastes!!!!");



        }
    }
}
