using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_Herencia.Clases
{
    //este es la clase padre
    public class Persona //Objeto Persona
    {

        //Atributos
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Edad { get; set; }

        // Método
        public void ImprimirPersona()
        {
            Console.WriteLine("Nombre: "+Nombre);
            Console.WriteLine("Apellido: " + Apellido);
            Console.WriteLine("Edad: " + Edad);
        }

        //Métodos que regresan valores
        //public int Numero()
        //{
        //    int num1 = 0;

        //    return 9;
        //}

        //public string Mensaje()
        //{
        //    int num1 = 0;

        //    return "Hola Mundo ";
        //}

    }
}
