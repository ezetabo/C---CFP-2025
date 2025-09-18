

using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Condicionales
{
    public class Program
    {

        private static void Main(string[] args)
        {

            Random numeroRandom = new Random();
            int numero;


            numero = numeroRandom.Next(1, 11);
            while (numero != 10)
            {
                numero = numeroRandom.Next(1, 11);
                Console.WriteLine(numero);
            }
            //do
            //{
            //    numero = numeroRandom.Next(1, 11);
            //    Console.WriteLine(numero);
            //} while (numero != 10);

        }
    }
}
