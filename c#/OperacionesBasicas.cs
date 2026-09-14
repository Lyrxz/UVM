using System;

namespace OperacionesBasicas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Calculadora Basica ---");
            
            Console.Write("Ingresa el primer numero: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            
            Console.Write("Ingresa el segundo numero: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            
            Console.WriteLine("\nResultados:");
            Console.WriteLine(string.Format("Suma: {0} + {1} = {2}", num1, num2, num1 + num2));
            Console.WriteLine(string.Format("Resta: {0} - {1} = {2}", num1, num2, num1 - num2));
            Console.WriteLine(string.Format("Multiplicacion: {0} * {1} = {2}", num1, num2, num1 * num2));
            
            if (num2 != 0)
                Console.WriteLine(string.Format("Division: {0} / {1} = {2}", num1, num2, num1 / num2));
            else
                Console.WriteLine("Division: No se puede dividir entre cero.");
                
            Console.ReadLine();
        }
    }
}
