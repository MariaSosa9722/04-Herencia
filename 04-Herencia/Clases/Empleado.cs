using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_Herencia.Clases
{
    public class Empleado : Persona
    {
        public float sueldo {  get; set; }

        public void Imprimir()
        { 
            base.ImprimirPersona();
            Console.WriteLine("Imprimir el sueldo "+sueldo);
        }
    }
}
