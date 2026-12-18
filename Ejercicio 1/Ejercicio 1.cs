using System;

class Program
{
    static void Main()
    {
        string[] id = new string[500];
        string[] tipo = new string[500];
        string[] destino = new string[500];
        string[] estado = new string[500];

        double[] temperatura = new double[500];
        double[] costo = new double[500];

        double[] perdidasZona = new double[4];
        int[] totalZona = new int[4];
        int[] fallasZona = new int[4];

        string[] zonas = { "Norte", "Sur", "Este", "Oeste" };

        int cantidadInsumos = 0;
        int totalAptos = 0;
        double montoAsegurado = 0;

        double sumaSur = 0;
        int cantidadSur = 0;

        double mayorCosto = -1;
        string idMasCaro = "";


        for (int i = 0; i < 500; i++)
        {
            Console.WriteLine("\nENVIO " + (i + 1));

            Console.Write("ID del paquete: ");
            id[i] = Console.ReadLine();

            Console.Write("Tipo (Vacuna, Suero, Insumo): ");
            tipo[i] = Console.ReadLine();

            Console.Write("Temperatura: ");
            temperatura[i] = double.Parse(Console.ReadLine());

            Console.Write("Destino (Norte, Sur, Este, Oeste): ");
            destino[i] = Console.ReadLine();

            Console.Write("Costo: ");
            costo[i] = double.Parse(Console.ReadLine());


            if (tipo[i].ToLower() == "vacuna")
            {
                if (temperatura[i] >= 2 && temperatura[i] <= 8)
                    estado[i] = "APTO";
                else
                    estado[i] = "DESCARTADO";
            }
            else if (tipo[i].ToLower() == "suero")
            {
                if (temperatura[i] >= 1 && temperatura[i] <= 15)
                    estado[i] = "APTO";
                else
                    estado[i] = "DESCARTADO";
            }
            else
            {
                estado[i] = "APTO";

                if (temperatura[i] > 25)
                    cantidadInsumos++;
            }


            int zona = -1;

            for (int j = 0; j < 4; j++)
            {
                if (destino[i].ToLower() == zonas[j].ToLower())
                    zona = j;
            }

            if (zona != -1)
            {
                totalZona[zona]++;

                if (estado[i] == "DESCARTADO")
                {
                    perdidasZona[zona] += costo[i];
                    fallasZona[zona]++;
                }
            }


            if (destino[i].ToLower() == "sur")
            {
                sumaSur += temperatura[i];
                cantidadSur++;
            }

            if (estado[i] == "APTO")
            {
                totalAptos++;
                montoAsegurado += costo[i];

                if (costo[i] > mayorCosto)
                {
                    mayorCosto = costo[i];
                    idMasCaro = id[i];
                }
            }
        }

        Console.WriteLine("\n--- PERDIDAS POR ZONA ---");

        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine(zonas[i] + ": $" + perdidasZona[i]);
        }

        // Para la zona con mayor porcentaje de fallas

        double mayorPorcentaje = -1;
        string zonaMayorFalla = "";

        for (int i = 0; i < 4; i++)
        {
            if (totalZona[i] > 0)
            {
                double porcentaje =
                    (double)fallasZona[i] / totalZona[i] * 100;

                Console.WriteLine(zonas[i] +
                    " - Fallas: " + porcentaje + "%");

                if (porcentaje > mayorPorcentaje)
                {
                    mayorPorcentaje = porcentaje;
                    zonaMayorFalla = zonas[i];
                }
            }
        }

        Console.WriteLine("\nZona con mayor porcentaje de fallas: "
            + zonaMayorFalla);


        Console.Write("\nIngrese el ID que desea buscar: ");
        string buscar = Console.ReadLine();

        bool encontrado = false;

        for (int i = 0; i < 500; i++)
        {
            if (id[i].ToLower() == buscar.ToLower())
            {
                encontrado = true;

                Console.WriteLine("\nID: " + id[i]);
                Console.WriteLine("Tipo: " + tipo[i]);
                Console.WriteLine("Temperatura: " + temperatura[i]);
                Console.WriteLine("Destino: " + destino[i]);
                Console.WriteLine("Costo: " + costo[i]);
                Console.WriteLine("Estado: " + estado[i]);

                if (estado[i] == "DESCARTADO")
                {
                    if (tipo[i].ToLower() == "vacuna")
                    {
                        if (temperatura[i] < 2)
                            Console.WriteLine("Grados por debajo: "
                                + (2 - temperatura[i]));
                        else
                            Console.WriteLine("Grados por encima: "
                                + (temperatura[i] - 8));
                    }
                    else if (tipo[i].ToLower() == "suero")
                    {
                        if (temperatura[i] < 1)
                            Console.WriteLine("Grados por debajo: "
                                + (1 - temperatura[i]));
                        else
                            Console.WriteLine("Grados por encima: "
                                + (temperatura[i] - 15));
                    }
                }
            }
        }

        if (!encontrado)
            Console.WriteLine("Paquete no encontrado.");

        // PROMEDIO DE TEMPERATURA DE ZONA SUR

        if (cantidadSur > 0)
        {
            Console.WriteLine("\nPromedio de temperatura Zona Sur: "
                + (sumaSur / cantidadSur));
        }
        else
        {
            Console.WriteLine("\nNo hay envios hacia Zona Sur.");
        }


        if (mayorCosto >= 0)
            Console.WriteLine("ID del producto apto mas caro: " + idMasCaro);
        else
            Console.WriteLine("No hay productos aptos.");

        Console.WriteLine("Insumos que superaron 25 grados: "
            + cantidadInsumos);


        double efectividad = (double)totalAptos / 500 * 100;

        Console.WriteLine("\n--- REPORTE FINAL ---");
        Console.WriteLine("Total de envios: 500");
        Console.WriteLine("Envios aptos: " + totalAptos);
        Console.WriteLine("Efectividad: " + efectividad + "%");
        Console.WriteLine("Monto total asegurado: $" + montoAsegurado);
    }
}
