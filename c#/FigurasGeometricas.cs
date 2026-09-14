using System;

namespace FigurasGeometricas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Figuras Geometricas ---");
            Console.WriteLine("1. Cuadrado\n2. Circulo\n3. Rombo\n4. Trapecio\n5. Triangulo");
            Console.Write("Elige una figura (1-5): ");
            int figura = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\nQue deseas calcular?");
            Console.WriteLine("1. Area\n2. Perimetro\n3. Ambos");
            Console.Write("Elige una opcion (1-3): ");
            int calculo = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            switch (figura)
            {
                case 1:
                    Console.Write("Ingresa la medida del lado: ");
                    double lado = Convert.ToDouble(Console.ReadLine());
                    if (calculo == 1 || calculo == 3) Console.WriteLine("Area: " + (lado * lado));
                    if (calculo == 2 || calculo == 3) Console.WriteLine("Perimetro: " + (lado * 4));
                    break;

                case 2:
                    Console.Write("Ingresa el radio del circulo: ");
                    double radio = Convert.ToDouble(Console.ReadLine());
                    if (calculo == 1 || calculo == 3) Console.WriteLine("Area: " + (Math.PI * Math.Pow(radio, 2)));
                    if (calculo == 2 || calculo == 3) Console.WriteLine("Perimetro: " + (2 * Math.PI * radio));
                    break;

                case 3:
                    if (calculo == 1 || calculo == 3)
                    {
                        Console.Write("Ingresa la Diagonal mayor: ");
                        double D = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Ingresa la diagonal menor: ");
                        double d = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Area: " + ((D * d) / 2));
                    }
                    if (calculo == 2 || calculo == 3)
                    {
                        Console.Write("Ingresa la medida de uno de los lados: ");
                        double ladoR = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Perimetro: " + (ladoR * 4));
                    }
                    break;

                case 4:
                    if (calculo == 1 || calculo == 3)
                    {
                        Console.Write("Ingresa la Base mayor: ");
                        double B = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Ingresa la base menor: ");
                        double b = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Ingresa la altura: ");
                        double h = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Area: " + (((B + b) / 2) * h));
                    }
                    if (calculo == 2 || calculo == 3)
                    {
                        Console.Write("Ingresa el lado 1: ");
                        double l1 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Ingresa el lado 2: ");
                        double l2 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Ingresa el lado 3: ");
                        double l3 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Ingresa el lado 4: ");
                        double l4 = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Perimetro: " + (l1 + l2 + l3 + l4));
                    }
                    break;

                case 5:
                    if (calculo == 1 || calculo == 3)
                    {
                        Console.Write("Ingresa la base: ");
                        double baseT = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Ingresa la altura: ");
                        double alturaT = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Area: " + ((baseT * alturaT) / 2));
                    }
                    if (calculo == 2 || calculo == 3)
                    {
                        Console.Write("Ingresa el lado 1: ");
                        double lado1 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Ingresa el lado 2: ");
                        double lado2 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Ingresa el lado 3: ");
                        double lado3 = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Perimetro: " + (lado1 + lado2 + lado3));
                    }
                    break;

                default:
                    Console.WriteLine("Opcion de figura no valida.");
                    break;
            }
            Console.ReadLine();
        }
    }
}
