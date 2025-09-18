
namespace RepasoFunciones
{
    public class Funciones
    {
        public static string Saludar(string saludo, ref string nombre)
        {

            nombre = "Pedro";
            string mensaje = $"{saludo} {nombre}";
            return mensaje;
        }

        public static bool IntentarParsear(string numerico, out int salida)
        {
            bool ok = true;

            foreach (char item in numerico)
            {
                if (!char.IsDigit(item))
                {
                    ok = false;
                    break;
                }
            }

            if (ok)
            {
                salida = int.Parse(numerico);
            }
            else
            {
                salida = 0;
            }

            return ok;
        }


        public static void Main(string[] args)
        {
            //string miNombre = "Ezequiel";
            //string saludo = "Buenas tardes";
            //string retorno;

            //retorno = Saludar(saludo,ref miNombre);

            //Console.WriteLine(retorno);


            //Console.WriteLine($"NOMBRE en el MAIN {miNombre}");




            int miNumero;
            string numeroString = "werwr";


            if (IntentarParsear(numeroString, out miNumero))
            {
                Console.WriteLine("Exito al parsear");
            }
            else
            {
                Console.WriteLine("El string no contiene algo del tipo numerico");
            }



            Console.WriteLine(miNumero);


        }



    }
}
