using System;

namespace PromedioAlumno
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Registro de Alumno ---");
            
            Console.Write("Nombre completo: ");
            string nombre = Console.ReadLine();
            
            Console.Write("Matricula: ");
            string matricula = Console.ReadLine();
            
            Console.Write("Plantel: ");
            string plantel = Console.ReadLine();
            
            Console.Write("Semestre: ");
            string semestre = Console.ReadLine();

            double[] calificaciones = new double[5];
            double suma = 0;

            Console.WriteLine("\nIngresa las 5 calificaciones:");
            for (int i = 0; i < 5; i++)
            {
                Console.Write("Calificacion " + (i + 1) + ": ");
                calificaciones[i] = Convert.ToDouble(Console.ReadLine());
                suma += calificaciones[i];
            }

            double promedio = suma / 5;

            Console.WriteLine("\n--- Resumen del Alumno ---");
            Console.WriteLine("Alumno: " + nombre + " | Matricula: " + matricula);
            Console.WriteLine("Plantel: " + plantel + " | Semestre: " + semestre);
            Console.WriteLine("Promedio Final: " + promedio.ToString("F2"));
            
            Console.ReadLine();
        }
    }
}
