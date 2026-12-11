/*
5- Un Data Center organiza sus servidores en una matriz de 10x10 (10 filas de gabinetes y 10
columnas de racks). Cada celda de la matriz almacena un valor entero que representa el
Porcentaje de Carga de CPU (0-100%) de ese servidor específico.
*/

using System;

class Program
{
    static void Main()
    {
        int[,] servidores = new int[10, 10];


        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                int carga = -1;

                while (carga < 0 || carga > 100)
                {
                    Console.Write("Servidor [" + i + "," + j + "]: ");
                    carga = int.Parse(Console.ReadLine());

                    if (carga < 0 || carga > 100)
                    {
                        Console.WriteLine("Ingrese un valor entre 0 y 100.");
                    }
                }

                servidores[i, j] = carga;
            }
        }


        Console.WriteLine("\n-- Servidores criticos --");

        bool hayCriticos = false;

        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                if (servidores[i, j] > 85)
                {
                    Console.WriteLine("Fila: " + i +
                                      " Columna: " + j +
                                      " Carga: " + servidores[i, j] + "%");

                    hayCriticos = true;
                }
            }
        }

        if (!hayCriticos)
        {
            Console.WriteLine("No hay servidores criticos.");
        }


        double mayorPromedio = -1;
        int filaMayor = 0;

        for (int i = 0; i < 10; i++)
        {
            int suma = 0;

            for (int j = 0; j < 10; j++)
            {
                suma += servidores[i, j];
            }

            double promedio = suma / 10.0;

            Console.WriteLine("Promedio de fila " + i +
                              ": " + promedio);

            if (promedio > mayorPromedio)
            {
                mayorPromedio = promedio;
                filaMayor = i;
            }
        }

        Console.WriteLine("Fila con mayor promedio: " + filaMayor);


        int mayor = servidores[0, 0];
        int menor = servidores[0, 0];

        int filaMax = 0;
        int columnaMax = 0;

        int filaMin = 0;
        int columnaMin = 0;

        int sumaTotal = 0;

        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                sumaTotal += servidores[i, j];

                if (servidores[i, j] > mayor)
                {
                    mayor = servidores[i, j];
                    filaMax = i;
                    columnaMax = j;
                }

                if (servidores[i, j] < menor)
                {
                    menor = servidores[i, j];
                    filaMin = i;
                    columnaMin = j;
                }
            }
        }

        Console.WriteLine("\nCarga maxima: " + mayor + "%");
        Console.WriteLine("Servidor: [" + filaMax + "," + columnaMax + "]");

        Console.WriteLine("Carga minima: " + menor + "%");
        Console.WriteLine("Servidor: [" + filaMin + "," + columnaMin + "]");

        int diferencia = mayor - menor;

        Console.WriteLine("Diferencia: " + diferencia + "%");

        if (diferencia > 50)
        {
            Console.WriteLine("Alerta: Desbalanceo del Cluster.");
        }
        else
        {
            Console.WriteLine("El cluster esta equilibrado.");
        }

        double promedioAntes = sumaTotal / 100.0;

        Console.WriteLine("\nPromedio antes del apagon: " +
                          promedioAntes);

        Console.Write("Ingrese la fila que desea apagar (0-9): ");
        int filaApagon = int.Parse(Console.ReadLine());

        if (filaApagon >= 0 && filaApagon < 10)
        {
            for (int j = 0; j < 10; j++)
            {
                servidores[filaApagon, j] = 0;
            }

            int nuevaSuma = 0;

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    nuevaSuma += servidores[i, j];
                }
            }

            double promedioDespues = nuevaSuma / 100.0;

            Console.WriteLine("Promedio despues del apagon: " +
                              promedioDespues);

            Console.WriteLine("El promedio bajo: " +
                              (promedioAntes - promedioDespues));
        }
        else
        {
            Console.WriteLine("Fila incorrecta.");
        }

        Console.WriteLine("\n-- Mapa de carga --");

        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                if (servidores[i, j] < 20)
                {
                    Console.Write("[.] ");
                }
                else if (servidores[i, j] < 80)
                {
                    Console.Write("[#] ");
                }
                else
                {
                    Console.Write("[!] ");
                }
            }

            Console.WriteLine();
        }


        int consumoTotal = 10000 + (2 * sumaTotal);

        Console.WriteLine("\nConsumo energetico total: " +
                          consumoTotal + " Watts");
    }
}
