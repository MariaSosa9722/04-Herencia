// See https://aka.ms/new-console-template for more information
using _04_Herencia.Clases;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("Hello, World!");

Persona persona1 = new Persona();
persona1.Nombre = "Juan";
persona1.Apellido = "Mendez";
persona1.Edad = 20;
Console.WriteLine("Los datos de personas son :");
persona1.ImprimirPersona();
Console.WriteLine("---------------------------------");



Empleado empleado1 = new Empleado();
empleado1.Nombre = "Maria";
empleado1.Apellido = "Sosa";
empleado1.sueldo = 1200;
Console.WriteLine("Los datos del empleado son: ");
empleado1.Imprimir();