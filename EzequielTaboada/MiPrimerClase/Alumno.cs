namespace MiPrimerClase
{
    public class Alumno
    { 
        private int legajo;
        private string nombre;
        private string medioDeComunicacion;
        private int nota1;
        private int nota2;
        private double promedioGeneral;

        #region CTOR     
        public Alumno()
        {
           
        }

        public Alumno(int legajo, string nombre)
        {           
            this.legajo = legajo;
            this.nombre = nombre;
            this.nota1 = 0;
            this.nota2 = 0;
        }
        public Alumno(string nombre,int legajo)
        {
            this.legajo = legajo;
            this.nombre = nombre;            
        }

        public Alumno(int nota1, int nota2)
        {
            this.nota1 = nota1;
            this.nota2 = nota2;
            
        }

        public Alumno(int legajo, string nombre, int nota1, int nota2)
        {
            this.legajo = legajo;
            this.nombre = nombre;
            this.nota1 = nota1;
            this.nota2 = nota2;
            
        }
        #endregion

        #region Setters
        public void SetNota1(int valor)
        {
            this.nota1 = valor;
        }

        public void SetNota2(int valor)
        {
            this.nota2 = valor;
        }
        public void SetMedioDeComunicacion(string valor)
        {
            this.medioDeComunicacion = valor;
        }
        #endregion

        #region Getters
        public int GetNota1()
        {
            return this.nota1;
        }

        public string GetNombre()
        {
            return this.nombre;
        }

        public int GetLegajo()
        {
            return this.legajo;
        }

        public int GetNota2()
        {
            return this.nota2;
        }
        public string GetMedioDeComunicacion()
        {
            return this.medioDeComunicacion;
        }
        public double GetPromedioGeneral()
        {
            this.CalcularPromedio();
            return this.promedioGeneral;
        }
        #endregion

        public string MostrarInfromacion()
        {
            return $"{this.legajo} - {this.nombre} - {this.promedioGeneral}";
        }

        private void CalcularPromedio()
        {
            int suma;
            suma = this.nota1 + this.nota2;
            this.promedioGeneral = (double)suma / 2;
        }
    }
}
