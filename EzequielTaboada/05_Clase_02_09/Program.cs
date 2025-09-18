
namespace _05_Clase_02_09
{
    internal class Program
    {
        public static int VerificarEntero(int numero, int minimo, int maximo)
        {
            while (numero < minimo || numero > maximo)
            {
                Console.Write("Reingrese: ");
                numero = int.Parse(Console.ReadLine());
            }

            return numero;

        }

        public static double VerificarDouble(double numero, double minimo, double maximo)
        {
            while (numero < minimo || numero > maximo)
            {
                Console.Write("Reingrese: ");
                numero = double.Parse(Console.ReadLine());
            }

            return numero;

        }

        public static int PedirNumeroEntero(string mensaje, int minimo, int maximo)
        {
            int numero;

            Console.Write(mensaje);
            numero = int.Parse(Console.ReadLine());
            numero = VerificarEntero(numero, minimo, maximo);

            return numero;
        }
        public static double PedirNumeroDouble(string mensaje, double minimo, double maximo)
        {
            double numero;

            Console.Write(mensaje);
            numero = double.Parse(Console.ReadLine());
            numero = VerificarDouble(numero, minimo, maximo);

            return numero;
        }

        public static string PedirCadena(string mensaje, int largo)
        {
            string cadena;

            Console.Write(mensaje);
            cadena = Console.ReadLine();
            //while (string.IsNullOrEmpty(cadena) || cadena.Length > largo)

            while (cadena == null || cadena == string.Empty || cadena.Trim().Length > largo)
            {
                Console.Write("Reingrese: ");
                cadena = Console.ReadLine();
            }


            return cadena;
        }

        public static double CalcularPromedioEntreDosEnteros(int numero1, int numero2)
        {
            double resultado;
            int suma;

            suma = numero1 + numero2;
            resultado = suma / 2;

            return resultado;
        }


        public static bool ValidarCadena(string cadena, string valor1, string valor2, string valor3)
        {
            bool ok = false;

            if (cadena == valor1 || cadena == valor2 || cadena == valor3)
            {
                ok = true;
            }

            return ok;

        }

        public static bool EsPar(int valor)
        {
            bool esPar = false;

            if (valor % 2 == 0)
            {
                esPar = true;
            }

            return esPar;
        }

        public static bool CalcularPromedioDeInt(int acumulado, int total, out double resultado)
        {

            bool exito = false;
            // REF: me da la opcion de escribir o no en esa variable
            // OUT: si o si debo escribir en esa variable
            resultado = 0;

            if (total != 0)
            {
                resultado = (double)acumulado / total;
                exito = true;
            }

            return exito;
        }

        public static bool CalcularPromedioDeDouble(double acumulado, double total, out double resultado)
        {

            bool exito = false;
            // REF: me da la opcion de escribir o no en esa variable
            // OUT: si o si debo escribir en esa variable
            resultado = 0;

            if (total != 0)
            {
                resultado = acumulado / total;
                exito = true;
            }

            return exito;
        }

        public static bool CalcularPorcentaje(double acumulado, double total, out double resultado)
        {
            bool exito = false;
            resultado = 0;

            if (total != 0)
            {
                resultado = acumulado / total * 100;
                exito = true;

            }

            return exito;
        }




        static void Main(string[] args)
        {
            //Legajo(validar entre 1000 y 2000)
            //Nombre(máximo de 25 caracteres)
            //Edad(entre 18 y 65)
            //Altura(entre 1.20 y 2.10 mts)
            //Género(Masculino, Femenino, Otro)
            //Promedio(Entre 1 y 10)
            int cantidadAlumnos = 3;
            int legajo;
            string nombre;
            int edad;
            double altura;
            string genero;
            double promedio;
            int acumuladorEdadesMasculinos = 0;
            int contadorMasculino = 0;
            int contadorFemenino = 0;
            int contadorOtro = 0;
            int edadMaximaFemenina = int.MinValue;
            string nombreFemeninoEdadMaxima = string.Empty;
            double acumuladorAlturaLegajosPares = 0;
            double promedioEdadesMasculinos;
            int contadorAlturasPares = 0;

            for (int i = 0; i < cantidadAlumnos; i++)
            {
                legajo = PedirNumeroEntero("Ingrese su legajo: ", 1000, 2000);
                nombre = PedirCadena("Ingrese su nombre: ", 25);
                edad = PedirNumeroEntero("Ingrese su edad: ", 18, 65);
                altura = PedirNumeroDouble("Ingrese su altura: ", 1.20, 2.10);
                do
                {
                    genero = PedirCadena("Ingrese su genero (Masculino - Femenino - Otro): ", 10);

                } while (!ValidarCadena(genero.ToLower(), "masculino", "femenino", "otro"));
                promedio = PedirNumeroDouble("Ingrese su promedio: ", 1, 10);

                //Porcentaje de alumnos de cada género.
                switch (genero)
                {
                    //Promedio de las edades de los alumnos de género Masculino.
                    case "masculino":
                        acumuladorEdadesMasculinos += edad;
                        contadorMasculino++;
                        break;
                    //Nombre de la alumna(de género Femenino) con edad máxima.
                    case "femenino":
                        if (edad > edadMaximaFemenina)
                        {
                            edadMaximaFemenina = edad;
                            nombreFemeninoEdadMaxima = nombre;
                        }
                        contadorFemenino++;
                        break;
                    case "otro":
                        contadorOtro++;
                        break;
                }

                //Promedio de altura de los legajos pares.
                if (EsPar(legajo))
                {
                    acumuladorAlturaLegajosPares += altura;
                    contadorAlturasPares++; 
                }


            }//fin for

            //Promedio de las edades de los alumnos de género Masculino.
            if (CalcularPromedioDeInt(acumuladorEdadesMasculinos, contadorMasculino, out promedioEdadesMasculinos))
            {
                Console.WriteLine($"El promedio de las edades del genero masculino es {promedioEdadesMasculinos}");
            }
            else
            {
                Console.WriteLine("No se pudo calcular el promedio de edades del genero masculino");
            }

            //Nombre de la alumna(de género Femenino) con edad máxima.
            if (contadorFemenino != 0)
            {
                Console.WriteLine($"Con {edadMaximaFemenina} años, {nombreFemeninoEdadMaxima} es la de mayor edad del genero femenino");
            }
            else
            {
                Console.WriteLine("No se ingreseron alumnos del genero femenino");
            }


            //Porcentaje de alumnos de cada género.
            if (CalcularPorcentaje(contadorMasculino,cantidadAlumnos, out double promedioGeneroMasculino))
            {
                Console.WriteLine($"El porcentaje de alumnos del genero masculino es {promedioGeneroMasculino}");
            }
            else
            {
                Console.WriteLine("No se pudo calcular el porcentaje de alumnos masculinos");
            }
            if (CalcularPorcentaje(contadorMasculino, cantidadAlumnos, out double promedioGeneroFemeninos))
            {
                Console.WriteLine($"El porcentaje de alumnos del genero femenino es {promedioGeneroFemeninos}");
            }
            else
            {
                Console.WriteLine("No se pudo calcular el porcentaje de alumnos Femeninos");
            }
            if (CalcularPorcentaje(contadorMasculino, cantidadAlumnos, out double promedioGeneroOtros))
            {
                Console.WriteLine($"El porcentaje de alumnos del genero Otros es {promedioGeneroOtros}");
            }
            else
            {
                Console.WriteLine("No se pudo calcular el porcentaje de alumnos Otros");
            }

            //Promedio de altura de los legajos pares.
            if (CalcularPromedioDeDouble(acumuladorAlturaLegajosPares,contadorAlturasPares,out double promedioAlturasPares))
            {
                Console.WriteLine($"El promedio de las alturas de legajo pares es {promedioAlturasPares}");
            }
            else
            {
                Console.WriteLine("No se pudo calcular el promedio de las alturas de legajo pares");
            }




        }//fin Main
    }//fin program
}//fin namespace
