/*
4-Un hotel de lujo tiene 5 pisos y cada piso tiene 10 habitaciones. El sistema debe gestionar el
estado de ocupación y el ingreso generado mediante una matriz de 5 x 10 donde se almacena el
precio de la habitación si está ocupada, o 0 si está vacía.
*/

using System;

class Program
{
    static void Main()
    {
        double[,] hotel = new double[5, 10];

        int opcion = 0;

        while (opcion != 8)
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("1. Registrar huesped");
            Console.WriteLine("2. Ingresos por piso");
            Console.WriteLine("3. Piso que genera mas dinero");
            Console.WriteLine("4. Porcentaje de ocupacion");
            Console.WriteLine("5. Habitaciones vacias");
            Console.WriteLine("6. Buscar pisos vacios");
            Console.WriteLine("7. Habitacion mas cara");
            Console.WriteLine("8. Salir");
            Console.WriteLine("");

            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese el piso (0-4): ");
                    int piso = int.Parse(Console.ReadLine());

                    Console.Write("Ingrese la habitacion (0-9): ");
                    int habitacion = int.Parse(Console.ReadLine());

                    if (piso >= 0 && piso < 5 &&
                        habitacion >= 0 && habitacion < 10)
                    {
                        if (hotel[piso, habitacion] == 0)
                        {
                            Console.Write("Ingrese el precio: ");
                            double precio = double.Parse(Console.ReadLine());

                            if (precio > 0)
                            {
                                hotel[piso, habitacion] = precio;

                                Console.WriteLine("Habitacion registrada.");
                            }
                            else
                            {
                                Console.WriteLine("Precio incorrecto.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("La habitacion ya esta ocupada.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Piso o habitacion incorrectos.");
                    }
                    break;

                case 2:
                    for (int i = 0; i < 5; i++)
                    {
                        double ingreso = 0;

                        for (int j = 0; j < 10; j++)
                        {
                            ingreso += hotel[i, j];
                        }

                        Console.WriteLine("Piso " + i +
                                          " - Ingreso: $" + ingreso);
                    }
                    break;

                case 3:
                    double mayorIngreso = -1;
                    int mejorPiso = 0;

                    for (int i = 0; i < 5; i++)
                    {
                        double ingreso = 0;

                        for (int j = 0; j < 10; j++)
                        {
                            ingreso += hotel[i, j];
                        }

                        if (ingreso > mayorIngreso)
                        {
                            mayorIngreso = ingreso;
                            mejorPiso = i;
                        }
                    }

                    Console.WriteLine("Piso que genera mas dinero: " +
                                      mejorPiso);

                    Console.WriteLine("Ingreso: $" + mayorIngreso);
                    break;

                case 4:
                    int ocupadas = 0;

                    for (int i = 0; i < 5; i++)
                    {
                        for (int j = 0; j < 10; j++)
                        {
                            if (hotel[i, j] > 0)
                            {
                                ocupadas++;
                            }
                        }
                    }

                    double porcentaje = ocupadas * 100.0 / 50;

                    Console.WriteLine("Habitaciones ocupadas: " +
                                      ocupadas);

                    Console.WriteLine("Porcentaje de ocupacion: " +
                                      porcentaje + "%");
                    break;

                case 5:
                    Console.Write("Ingrese el piso (0-4): ");
                    int buscarPiso = int.Parse(Console.ReadLine());

                    if (buscarPiso >= 0 && buscarPiso < 5)
                    {
                        bool hayVacias = false;

                        for (int j = 0; j < 10; j++)
                        {
                            if (hotel[buscarPiso, j] == 0)
                            {
                                Console.WriteLine("Habitacion vacia: " + j);
                                hayVacias = true;
                            }
                        }

                        if (!hayVacias)
                        {
                            Console.WriteLine("No hay habitaciones vacias.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Piso incorrecto.");
                    }
                    break;

                case 6:
                    bool hayPisosVacios = false;

                    for (int i = 0; i < 5; i++)
                    {
                        bool vacio = true;

                        for (int j = 0; j < 10; j++)
                        {
                            if (hotel[i, j] != 0)
                            {
                                vacio = false;
                            }
                        }

                        if (vacio)
                        {
                            Console.WriteLine("El piso " + i + " esta vacio.");
                            hayPisosVacios = true;
                        }
                    }

                    if (!hayPisosVacios)
                    {
                        Console.WriteLine("No hay pisos vacios.");
                    }
                    break;

                case 7:
                    double precioMayor = 0;
                    int pisoMayor = -1;
                    int habitacionMayor = -1;

                    for (int i = 0; i < 5; i++)
                    {
                        for (int j = 0; j < 10; j++)
                        {
                            if (hotel[i, j] > precioMayor)
                            {
                                precioMayor = hotel[i, j];
                                pisoMayor = i;
                                habitacionMayor = j;
                            }
                        }
                    }

                    if (pisoMayor != -1)
                    {
                        Console.WriteLine("Habitacion mas cara:");
                        Console.WriteLine("Piso: " + pisoMayor);
                        Console.WriteLine("Habitacion: " + habitacionMayor);
                        Console.WriteLine("Precio: $" + precioMayor);
                    }
                    else
                    {
                        Console.WriteLine("No hay habitaciones ocupadas.");
                    }
                    break;

                case 8:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Ingrese bien el numero.");
                    break;
            }
        }
    }
}
