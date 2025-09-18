namespace RepasoWhileEj01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Validación de contraseña
            //Pedir al usuario que ingrese una contraseña(string) y repetir hasta
            //que escriba "1234".Mostrar cuántos intentos le tomó.

            string paswordCorrecta = "1234";
            string passwordIngresada;
            int contadorIntentos = 0;

            Console.Write("Ingrese su contraseña: ");
            passwordIngresada = Console.ReadLine();
            while (passwordIngresada != paswordCorrecta)
            {
                Console.Write("Ingrese su contraseña: ");
                passwordIngresada = Console.ReadLine();
                contadorIntentos++;
            }
            Console.WriteLine($"Bienvenido, le tomo {contadorIntentos} intentos poder ingresar");   



        }
    }
}
