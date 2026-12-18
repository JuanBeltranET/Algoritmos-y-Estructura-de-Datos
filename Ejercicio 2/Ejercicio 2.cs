using System;

class Program
{
    static void Main()
    {
        double[,] habitaciones = new double[5, 10];

        int opcion = 1;

        while (opcion != 0)
        {
            Console.WriteLine("\n--- HOTEL ---");
            Console.WriteLine("1. Registrar huesped");
            Console.WriteLine("2. Mostrar ingresos por piso");
            Console.WriteLine("3. Mostrar piso que mas dinero genera");
            Console.WriteLine("4. Mostrar porcentaje de ocupacion");
            Console.WriteLine("5. Mostrar habitaciones vacias");
            Console.WriteLine("6. Buscar pisos vacios");
            Console.WriteLine("7. Buscar habitacion VIP");
            Console.WriteLine("0. Salir");

            Console.Write("Ingrese una opcion: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    int piso, habitacion;

                    Console.Write("Ingrese piso (0-4): ");
                    piso = int.Parse(Console.ReadLine());

                    Console.Write("Ingrese habitacion (0-9): ");
                    habitacion = int.Parse(Console.ReadLine());

                    if (piso >= 0 && piso < 5 &&
                        habitacion >= 0 && habitacion < 10)
                    {
                        if (habitaciones[piso, habitacion] == 0)
                        {
                            Console.Write("Ingrese precio: ");
                            double precio = double.Parse(Console.ReadLine());

                            if (precio > 0)
                            {
                                habitaciones[piso, habitacion] = precio;
                                Console.WriteLine("Habitacion registrada.");
                            }
                            else
                            {
                                Console.WriteLine("Precio invalido.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("La habitacion ya esta ocupada.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Piso o habitacion invalida.");
                    }

                    break;

                case 2:

                    Console.WriteLine("\n--- INGRESOS POR PISO ---");

                    for (int i = 0; i < 5; i++)
                    {
                        double total = 0;

                        for (int j = 0; j < 10; j++)
                        {
                            total += habitaciones[i, j];
                        }

                        Console.WriteLine("Piso " + i + ": $" + total);
                    }

                    break;

                case 3:

                    double mayorIngreso = -1;
                    int pisoMayor = -1;

                    for (int i = 0; i < 5; i++)
                    {
                        double total = 0;

                        for (int j = 0; j < 10; j++)
                        {
                            total += habitaciones[i, j];
                        }

                        if (total > mayorIngreso)
                        {
                            mayorIngreso = total;
                            pisoMayor = i;
                        }
                    }

                    Console.WriteLine("El piso que mas dinero genera es: "
                        + pisoMayor);

                    Console.WriteLine("Ingreso: $" + mayorIngreso);

                    break;

                case 4:

                    int ocupadas = 0;

                    for (int i = 0; i < 5; i++)
                    {
                        for (int j = 0; j < 10; j++)
                        {
                            if (habitaciones[i, j] > 0)
                                ocupadas++;
                        }
                    }

                    double porcentaje = (double)ocupadas / 50 * 100;

                    Console.WriteLine("Habitaciones ocupadas: " + ocupadas);
                    Console.WriteLine("Porcentaje de ocupacion: "
                        + porcentaje + "%");

                    break;

                case 5:

                    Console.Write("Ingrese el piso (0-4): ");
                    int pisoBuscar = int.Parse(Console.ReadLine());

                    if (pisoBuscar >= 0 && pisoBuscar < 5)
                    {
                        Console.WriteLine("Habitaciones vacias:");

                        for (int j = 0; j < 10; j++)
                        {
                            if (habitaciones[pisoBuscar, j] == 0)
                            {
                                Console.WriteLine("Habitacion " + j);
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Piso invalido.");
                    }

                    break;

                case 6:

                    Console.WriteLine("\n--- PISOS VACIOS ---");

                    for (int i = 0; i < 5; i++)
                    {
                        bool vacio = true;

                        for (int j = 0; j < 10; j++)
                        {
                            if (habitaciones[i, j] != 0)
                            {
                                vacio = false;
                            }
                        }

                        if (vacio)
                        {
                            Console.WriteLine("El piso " + i
                                + " esta vacio. Enviar limpieza.");
                        }
                    }

                    break;

                case 7:

                    double precioMayor = 0;
                    int pisoVIP = -1;
                    int habitacionVIP = -1;

                    for (int i = 0; i < 5; i++)
                    {
                        for (int j = 0; j < 10; j++)
                        {
                            if (habitaciones[i, j] > precioMayor)
                            {
                                precioMayor = habitaciones[i, j];
                                pisoVIP = i;
                                habitacionVIP = j;
                            }
                        }
                    }

                    if (pisoVIP != -1)
                    {
                        Console.WriteLine("Habitacion VIP:");
                        Console.WriteLine("Piso: " + pisoVIP);
                        Console.WriteLine("Habitacion: " + habitacionVIP);
                        Console.WriteLine("Precio: $" + precioMayor);
                    }
                    else
                    {
                        Console.WriteLine("No hay habitaciones ocupadas.");
                    }

                    break;

                case 0:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opcion incorrecta.");
                    break;
            }
        }
    }
}
