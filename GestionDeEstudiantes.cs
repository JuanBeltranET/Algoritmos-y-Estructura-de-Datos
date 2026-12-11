/*
1-Realizar un programa de un sistema de gestión de estudiantes.
El programa debe poder:
● Registrar hasta 10 nuevos estudiantes en un arreglo.
● Mostrar todos los estudiantes registrados hasta el momento o un mensaje de error en
caso de que no haya ninguno.
● Calcular el promedio de cada alumno.
● Buscar estudiante por nombre
● Mostrar estudiantes con mayor notas al promedio de la clase.
● Mostrar mejor y peor nota.
● Y una opción de salir del sistema vs. total) y el monto total asegurado (suma de costos
de productos aptos).
*/

class Program
{
    static void Main()
    {
        string[] nombres = new string[10];

        double[] nota1 = new double[10];
        double[] nota2 = new double[10];
        double[] nota3 = new double[10];
        int cantidad = 0;
        int opcion = 0;

        while (opcion != 7)
        {
            Console.WriteLine("1. Registrar estudiante");
            Console.WriteLine("2. Mostrar estudiantes");
            Console.WriteLine("3. Calcular promedio");
            Console.WriteLine("4. Buscar estudiante");
            Console.WriteLine("5. Superan el promedio de la clase");
            Console.WriteLine("6. Mejor y peor nota");
            Console.WriteLine("7. Salir");

            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(Console.ReadLine());
            
            switch (opcion)
            {
                case 1:
                    if (cantidad <= 10)
                    {
                        Console.WriteLine("Nombre: ");
                        nombres[cantidad] = Console.ReadLine();
                        Console.WriteLine("Primera Nota: ");
                        nota1[cantidad] = double.Parse(Console.ReadLine());
                        Console.WriteLine("Segunda Nota: ");
                        nota2[cantidad] = double.Parse(Console.ReadLine());
                        Console.WriteLine("Tercera Nota: ");
                        nota3[cantidad] = double.Parse(Console.ReadLine());

                        cantidad ++;
                        Console.WriteLine("Estudiante registrado");
                    }
                    else
                    {
                        Console.WriteLine("No hay espacio disponible");
                    }
                    break;
                case 2:
                    if (cantidad == 0)
                    {
                        Console.WriteLine("No hay alumnos registrados");
                    }
                    else
                    {
                        for (int i = 0; i < cantidad; i++)
                        {
                            Console.WriteLine("Nombre: " + nombres[i]);
                        }
                    }
                    break;
                case 3:
                    if (cantidad > 0)
                    {
                        for (int i = 0;i < cantidad; i++)
                        {
                            double promedio = ((nota1[i] + nota2[i] + nota3[i]) / 3);
                            Console.WriteLine(nombres[i] + " - Promedio: " + promedio);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No hay estudiantes");
                    }
                    break;
                case 4:
                    Console.Write("Ingrese el nombre para buscar: ");
                    string buscar = Console.ReadLine();
                    bool encontrado = false;
                    for (int i = 0; i < cantidad; i++)
                    {
                        if (nombres[i] == buscar)
                        {
                            Console.WriteLine("Estudiante encontrado: " + nombres[i]);
                            encontrado = true;
                        }
                    }
                    if (!encontrado)
                    {
                        Console.WriteLine("Estudiante no encontrado");
                    }
                    break;
                case 5:
                    if (cantidad > 0)
                    {
                        double suma = 0;
                        for (int i = 0; i < cantidad; i++)
                        {
                            double promedio = ((nota1[i] + nota2[i] + nota3[i]) / 3);
                            suma += promedio;
                        }
                        double promedioClase = suma / cantidad;
                        Console.WriteLine("Promedio de la clase: " + promedioClase);
                        for (int i = 0; i < cantidad; i++)
                        {
                            double promedio = ((nota1[i] + nota2[i] + nota3[i]) / 3);
                            if (promedio > promedioClase)
                            {
                                Console.WriteLine(nombres[i]);
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("No hay estudiantes.");
                    }
                    break;
                case 6:
                    if (cantidad > 0)
                    {
                        double mayor = nota1[0];
                        double menor = nota1[0];

                        for (int i = 0; i < cantidad; i++)
                        {
                            if (nota1[i] > mayor)
                                mayor = nota1[i];
                            if (nota1[i] < menor)
                                menor = nota1[i];
                            if (nota2[i] > mayor)
                                mayor = nota2[i];
                            if (nota2[i] < menor)
                                menor = nota2[i];
                            if (nota3[i] > mayor)
                                mayor = nota3[i];
                            if (nota3[i] < menor)
                                menor = nota3[i];
                        }
                        Console.WriteLine("Mejor nota: " + mayor);
                        Console.WriteLine("Peor nota: " + menor);
                    }
                    else
                    {
                        Console.WriteLine("No hay estudiantes");
                    }
                    break;
                case 7:
                    Console.WriteLine("Saliendo...");
                    break;
                default:
                    Console.WriteLine("-- Ingrese bien el numero");
                    break;
            }
        }
    }
}