/*
2-Escribir una función/método llamado busquedaB que toma un arreglo de enteros ordenados
de manera ascendente y un entero. El método debe buscar el entero en el arreglo de manera
eficiente, aprovechando que los elementos del arreglo se encuentran ordenados de manera
ascendente. Si el entero se encuentra entre los elementos del arreglo, el método debe devolver la
posición en la que se encuentra, caso contrario debe devolver un valor que permita identificar a
quien llama a la función/método que el entero no se encuentra en el arreglo. 
*/
using System;
class Program
{
    static int busquedaB(int[] numeros, int buscar)
    {
        int inicio = 0;
        int fin = numeros.Length - 1;

        while (inicio <= fin)
        {
            int medio = inicio + (fin - inicio) / 2;
            Console.WriteLine("Buscando en posicion: " + medio);
            if (numeros[medio] == buscar)
            {
                return medio;
            }
            else if (buscar > numeros[medio])
            {
                inicio = medio++;
            }
            else
            {
                fin = medio--;
            }
        }
        return -1;
    }
    static void Main()
    {
        int[] numeros = { 2, 5, 8, 12, 16, 20, 25, 30 };
        Console.Write("Ingrese un numero: ");
        int buscar = int.Parse(Console.ReadLine());
        int posicion = busquedaB(numeros, buscar);
        if (posicion != -1)
        {
            Console.WriteLine("Numero encontrado en posicion: " + posicion);
        }
        else
        {
            Console.WriteLine("Numero no encontrado.");
        }
    }
}