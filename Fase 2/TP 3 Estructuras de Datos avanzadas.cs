
using System;
using System.Collections.Generic;

struct Videojuego
{
    public int id;
    public string titulo;
    public double precio;
    public int stock;
}

class GestionInventario
{
    public static Videojuego[] videojuegos = new Videojuego[5];
    public static int cantidadVideojuegos = 5;

    public static void CargarVideojuegos()
    {
        videojuegos[0] = new Videojuego { id = 1, titulo = "Minecraft", precio = 15000, stock = 10 };
        videojuegos[1] = new Videojuego { id = 2, titulo = "GTA V", precio = 20000, stock = 8 };
        videojuegos[2] = new Videojuego { id = 3, titulo = "FIFA 25", precio = 30000, stock = 5 };
        videojuegos[3] = new Videojuego { id = 4, titulo = "God of War", precio = 25000, stock = 7 };
        videojuegos[4] = new Videojuego { id = 5, titulo = "Resident Evil", precio = 18000, stock = 6 };
    }

    public static void MostrarCatalogo()
    {
        Console.WriteLine("\n--- CATALOGO DE VIDEOJUEGOS ---");

        for (int i = 0; i < cantidadVideojuegos; i++)
        {
            Console.WriteLine("ID: " + videojuegos[i].id);
            Console.WriteLine("Titulo: " + videojuegos[i].titulo);
            Console.WriteLine("Precio: $" + videojuegos[i].precio);
            Console.WriteLine("Stock: " + videojuegos[i].stock);
            Console.WriteLine("----------------------");
        }
    }

    public static int BuscarVideojuego(int id)
    {
        for (int i = 0; i < cantidadVideojuegos; i++)
        {
            if (videojuegos[i].id == id)
            {
                return i;
            }
        }

        return -1;
    }
    
    
    public static void BuscarPorTitulo()
    {
        Console.WriteLine("\n1. Buscar por ID");
        Console.WriteLine("2. Buscar por titulo");
        Console.Write("Seleccione: ");

        int opcion;

        if (!int.TryParse(Console.ReadLine(), out opcion))
        {
            Console.WriteLine("Opcion incorrecta.");
            return;
        }

        if (opcion == 1)
        {
            int id;

            Console.Write("Ingrese el ID: ");

            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("ID incorrecto.");
                return;
            }

            int posicion = BuscarVideojuego(id);

            if (posicion != -1)
            {
            Console.WriteLine("Encontrado: " + videojuegos[posicion].titulo);
            Console.WriteLine("Precio: $" + videojuegos[posicion].precio);
            Console.WriteLine("Stock: " + videojuegos[posicion].stock);
            }
            else
            {
            Console.WriteLine("Videojuego inexistente.");
            }
        }
        else if (opcion == 2)
        {
            Console.Write("Ingrese el titulo: ");
            string titulo = Console.ReadLine();

            bool encontrado = false;

            for (int i = 0; i < cantidadVideojuegos; i++)
            {
                if (videojuegos[i].titulo.ToLower() == titulo.ToLower())
                {
                    Console.WriteLine("Encontrado: " + videojuegos[i].titulo);
                    Console.WriteLine("ID: " + videojuegos[i].id);
                    Console.WriteLine("Precio: $" + videojuegos[i].precio);
                    Console.WriteLine("Stock: " + videojuegos[i].stock);

                    encontrado = true;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("Videojuego inexistente.");
            }
        }
        else
        {
            Console.WriteLine("Opcion incorrecta.");
        }
    }

}

class GestionGondolas
{
    public static string[,] gondolas =
    {
        { "Minecraft", "GTA V", "FIFA 25" },
        { "God of War", "Resident Evil", "Vacio" }
    };

    public static void MostrarGondolas()
    {
        Console.WriteLine("\n--- MAPA DE GONDOLAS ---");

        for (int fila = 0; fila < gondolas.GetLength(0); fila++)
        {
            for (int columna = 0; columna < gondolas.GetLength(1); columna++)
            {
                Console.Write("[" + gondolas[fila, columna] + "] ");
            }

            Console.WriteLine();
        }
    }

    public static void ConsultarUbicacion()
    {
        int fila;
        int columna;

        Console.Write("Ingrese el pasillo (0 o 1): ");
        if (!int.TryParse(Console.ReadLine(), out fila))
        {
            Console.WriteLine("Dato incorrecto.");
            return;
        }

        Console.Write("Ingrese el estante (0, 1 o 2): ");
        if (!int.TryParse(Console.ReadLine(), out columna))
        {
            Console.WriteLine("Dato incorrecto.");
            return;
        }

        if (fila >= 0 && fila < gondolas.GetLength(0) &&
            columna >= 0 && columna < gondolas.GetLength(1))
        {
            Console.WriteLine("Producto ubicado: " + gondolas[fila, columna]);
        }
        else
        {
            Console.WriteLine("Ubicacion inexistente.");
        }
    }
}

class GestionClientes
{
    public static Queue<string> clientes = new Queue<string>();

    public static void RegistrarCliente()
    {
        Console.Write("\nIngrese el nombre del cliente: ");
        string nombre = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("Nombre incorrecto.");
            return;
        }

        clientes.Enqueue(nombre);

        Console.WriteLine("Cliente agregado a la cola.");
    }

    public static void MostrarCola()
    {
        Console.WriteLine("\n--- COLA DE CLIENTES ---");

        if (clientes.Count == 0)
        {
            Console.WriteLine("No hay clientes esperando.");
            return;
        }

        Console.WriteLine("Siguiente cliente: " + clientes.Peek());

        foreach (string cliente in clientes)
        {
            Console.WriteLine(cliente);
        }
    }

    public static string AtenderCliente()
    {
        if (clientes.Count == 0)
        {
            Console.WriteLine("No hay clientes para atender.");
            return "";
        }

        string cliente = clientes.Dequeue();

        Console.WriteLine("Atendiendo a: " + cliente);

        return cliente;
    }
}

class GestionVentas
{
    public static double totalVentas = 0;
    public static int cantidadVentas = 0;

    public static void ProcesarVenta()
    {
        string cliente = GestionClientes.AtenderCliente();

        if (cliente == "")
        {
            return;
        }

        GestionInventario.MostrarCatalogo();

        int id;
        Console.Write("\nIngrese el ID del videojuego que desea comprar: ");

        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("ID incorrecto.");
            return;
        }

        int posicion = GestionInventario.BuscarVideojuego(id);

        if (posicion == -1)
        {
            Console.WriteLine("Videojuego inexistente.");
            return;
        }

        int cantidad;
        Console.Write("Ingrese la cantidad que desea comprar: ");

        if (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
        {
            Console.WriteLine("Cantidad incorrecta.");
            return;
        }

        if (GestionInventario.videojuegos[posicion].stock >= cantidad)
        {
            double total = GestionInventario.videojuegos[posicion].precio * cantidad;

            GestionInventario.videojuegos[posicion].stock -= cantidad;

            totalVentas += total;
            cantidadVentas++;

            Console.WriteLine("\n--- VENTA REALIZADA ---");
            Console.WriteLine("Cliente: " + cliente);
            Console.WriteLine("Producto: " + GestionInventario.videojuegos[posicion].titulo);
            Console.WriteLine("Cantidad: " + cantidad);
            Console.WriteLine("Total a pagar: $" + total);
        }
        else
        {
            Console.WriteLine("No hay suficiente stock.");
        }
    }

    public static void MostrarVentas()
    {
        Console.WriteLine("\n--- RESUMEN DE VENTAS ---");
        Console.WriteLine("Cantidad de ventas: " + cantidadVentas);
        Console.WriteLine("Total recaudado: $" + totalVentas);
    }
}

class Program
{
    static void Main(string[] args)
    {
        GestionInventario.CargarVideojuegos();

        int opcion;

        do
        {
            Console.WriteLine("\n===== PIXELSTORE =====");
            Console.WriteLine("1. Ver catalogo e inventario");
            Console.WriteLine("2. Buscar videojuego");
            Console.WriteLine("3. Ver mapa de gondolas");
            Console.WriteLine("4. Consultar ubicacion");
            Console.WriteLine("5. Registrar cliente");
            Console.WriteLine("6. Mostrar cola de clientes");
            Console.WriteLine("7. Atender cliente y procesar venta");
            Console.WriteLine("8. Mostrar resumen de ventas");
            Console.WriteLine("0. Salir");
            Console.Write("\nSeleccione una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                opcion = -1;
            }

            switch (opcion)
            {
                case 1:
                    GestionInventario.MostrarCatalogo();
                    break;

                case 2:
                    GestionInventario.BuscarPorTitulo();
                    break;

                case 3:
                    GestionGondolas.MostrarGondolas();
                    break;

                case 4:
                    GestionGondolas.ConsultarUbicacion();
                    break;

                case 5:
                    GestionClientes.RegistrarCliente();
                    break;

                case 6:
                    GestionClientes.MostrarCola();
                    break;

                case 7:
                    GestionVentas.ProcesarVenta();
                    break;

                case 8:
                    GestionVentas.MostrarVentas();
                    break;

                case 0:
                    Console.WriteLine("Gracias por utilizar PixelStore.");
                    break;

                default:
                    Console.WriteLine("Opcion incorrecta.");
                    break;
            }

        } while (opcion != 0);
    }
}
