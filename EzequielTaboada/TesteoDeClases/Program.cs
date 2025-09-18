using MiPrimerClase;

namespace TesteoDeClases
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Alumno miAlumno1 = new Alumno(154,"Juan Lopez");
            Alumno miAlumno2 = new Alumno();
            Alumno miAlumno3 = new Alumno(200, "Juan Carlos Gomez",5,8);
            Alumno miAlumno4 = new Alumno("Raul Perez",254);
            Alumno miAlumno5 = new Alumno("Raul Perez",254);
            int num1 = 58;
            int num2 = 58;

            if (num1 == num2)
            {
                Console.WriteLine("Son iguales");
            }
            else
            {
                Console.WriteLine("Son distintos");
            }

            if (miAlumno4 == miAlumno5)
            {
                Console.WriteLine("Son iguales");
            }
            else
            {
                Console.WriteLine("Son distintos");
            }

            Console.WriteLine(miAlumno3.GetPromedioGeneral());


            

            

           

          
        }
    }
}
