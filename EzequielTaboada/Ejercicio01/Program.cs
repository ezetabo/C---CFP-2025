namespace Ejercicio01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numeroUno;
            int numeroDos;
            int suma;
            string lecturaDeConsola;

            Console.Write("Ingrese el primer numero: ");
            lecturaDeConsola = Console.ReadLine();
            numeroUno = int.Parse(lecturaDeConsola); //conversion de la variable lectura de consola

            Console.Write("Ingrese el segundo numero: ");
            lecturaDeConsola = Console.ReadLine();
            numeroDos = int.Parse(lecturaDeConsola);

            suma = numeroUno + numeroDos;


            Console.WriteLine($"la suma entre {numeroUno} y {numeroDos} es {suma}");
        }
    }
}
