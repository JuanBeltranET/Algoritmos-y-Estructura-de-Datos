/*
3- Escribir un método que dada una matriz de enteros devuelva la suma de los elementos que
contiene la matriz.
3.1-Escribir un método que dada una matriz de enteros devuelva la columna que contiene el
máximo elemento de la matriz.
*/
using System;
class Program
{
    static int SumarMatriz(int[,] matriz)
    {
        int suma = 0;
        for (int i = 0; i < matriz.GetLength(0); i++)
        {
            for (int j = 0; j < matriz.GetLength(1); j++)
            {
                suma += matriz[i, j];
            }
        }
        return suma;
    }
    static int ColumnaMayor(int[,] matriz)
    {
        int mayor = matriz[0, 0];
        int columna = 0;
        for (int i = 0;i < matriz.GetLength(0); i++)
        {
            for(int j = 0; j < matriz.GetLength(1); j++)
            {
                if (matriz[i, j] > mayor)
                {
                    mayor = matriz[i, j];
                    columna = j;
                }
            }
        }
        return columna;
    }
    static void Main()
    {
        int[,] matriz =
        {
            { 5, 8, 2 },
            { 4, 15, 6 },
            { 9, 3, 12 }
        };
        int suma = SumarMatriz(matriz);
        int columna = ColumnaMayor(matriz);
        Console.WriteLine("Suma de la matriz: " + suma);
        Console.WriteLine("Columna del numero mayor: " + columna);
    }
}