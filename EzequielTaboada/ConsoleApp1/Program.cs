namespace RepasoForEj02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Tabla de multiplicar personalizada
            //Pedir un número entero y mostrar su tabla de multiplicar del 1 al 10,
            //pero solo los resultados mayores a 20.
            int numeroIngresado;
            int resultado;
              
                Console.Write("Ingrese un numero entero: ");
                numeroIngresado = int.Parse(Console.ReadLine());

                for (int i = 1; i <= 10; i++)
                {
                    resultado = numeroIngresado * i;
                    if (resultado > 20)
                    {
                        Console.WriteLine($"{numeroIngresado} * {i} = {resultado}");

                    }
                }
           



        }
    }
}
