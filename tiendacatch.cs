using System;

namespace MySolution;

class Program
{
    static void Main(string[] args)
    {
        int opcion;

        do
        {
            Console.WriteLine("\nREPORTES DE LA TIENDITA");
            Console.WriteLine("1. Tabla de precios por cantidad");
            Console.WriteLine("2. Ventas de la semana");
            Console.WriteLine("3. Total de piezas en promoción");
            Console.WriteLine("4. Salir");
            Console.Write("Elige una opción: ");

            try
            {
                opcion = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Error: tienes que escribir un número, no una letra.");
                opcion = 0;
                continue;
            }

            switch (opcion)
            {
                case 1:
                    try
                    {
                        Console.WriteLine("\nTABLA DE PRECIOS");
                        Console.Write("Ingresa el precio del producto: ");
                        double precio = double.Parse(Console.ReadLine());

                        for (int i = 1; i <= 10; i++)
                        {
                            double totalFila = precio * i;

                            if (i >= 6)
                            {
                                totalFila = totalFila * 0.9;
                                Console.WriteLine($"{i} pieza(s) = ${totalFila:F2} (con descuento)");
                            }
                            else
                            {
                                Console.WriteLine($"{i} pieza(s) = ${totalFila:F2}");
                            }
                        }
                    }
                    catch
                    {
                        Console.WriteLine("Error: tienes que escribir un número.");
                    }
                    break;

                case 2:
                    try
                    {
                        Console.WriteLine("\nVENTAS DE LA SEMANA");
                        double total = 0;
                        double mayor = 0;
                        int diaMayor = 1;
                        int diasMayores1000 = 0;

                        for (int dia = 1; dia <= 7; dia++)
                        {
                            Console.Write($"Venta del día {dia}: $");
                            double venta = double.Parse(Console.ReadLine());
                            total += venta;

                            if (venta > mayor)
                            {
                                mayor = venta;
                                diaMayor = dia;
                            }

                            if (venta > 1000)
                            {
                                diasMayores1000++;
                            }
                        }

                        double promedio = total / 7;
                        Console.WriteLine($"Total: ${total:F2}");
                        Console.WriteLine($"Promedio: ${promedio:F2}");
                        Console.WriteLine($"Venta más alta: ${mayor:F2} el día {diaMayor}");
                        Console.WriteLine($"Días con venta mayor a $1000: {diasMayores1000}");
                    }
                    catch
                    {
                        Console.WriteLine("Error: tienes que escribir un número.");
                    }
                    break;

                case 3:
                    try
                    {
                        Console.WriteLine("\nTOTAL DE PIEZAS EN PROMOCIÓN");
                        Console.Write("Ingresa cuántos días dura la promoción: ");
                        int n = int.Parse(Console.ReadLine());

                        if (n < 1 || n > 20)
                        {
                            Console.WriteLine("Cantidad inválida");
                        }
                        else
                        {
                            int totalPiezas = 0;
                            long producto = 1;
                            int pares = 0;
                            int impares = 0;

                            for (int dia = 1; dia <= n; dia++)
                            {
                                char tipo;
                                bool esPar = dia % 2 == 0;

                                if (esPar)
                                {
                                    pares++;
                                    tipo = 'P';
                                }
                                else
                                {
                                    impares++;
                                    tipo = 'I';
                                }

                                Console.WriteLine($"Día {dia}: se regalaron {dia} pieza(s) - {tipo}");
                                totalPiezas += dia;
                                producto = producto * dia;
                            }

                            Console.WriteLine($"Total de piezas regaladas: {totalPiezas}");
                            Console.WriteLine($"Producto de los días: {producto}");
                            Console.WriteLine($"Días pares: {pares}");
                            Console.WriteLine($"Días impares: {impares}");
                        }
                    }
                    catch
                    {
                        Console.WriteLine("Error: tienes que escribir un número.");
                    }
                    break;

                case 4:
                    Console.WriteLine("Gracias por usar los reportes de la tiendita");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 4);
    }
}
