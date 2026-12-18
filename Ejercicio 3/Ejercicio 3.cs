using System;
using MySql.Data.MySqlClient;
/*
CREATE DATABASE hotel;

USE hotel;

CREATE TABLE Envios (
	id int auto_increment,
    id_paquete varchar(20),
    tipo varchar(20),
    temperatura double,
    destino varchar(20),
    costo double,
    estado varchar(20)
);
*/
class Program
{
    static string conexion =
        "Server=localhost;Database=hotel_db;Uid=root;Pwd=;";

    static void RegistrarEnvio()
    {
        Console.Write("ID del paquete: ");
        string id = Console.ReadLine();

        Console.Write("Tipo: ");
        string tipo = Console.ReadLine();

        Console.Write("Temperatura: ");
        double temperatura = double.Parse(Console.ReadLine());

        Console.Write("Destino: ");
        string destino = Console.ReadLine();

        Console.Write("Costo: ");
        double costo = double.Parse(Console.ReadLine());

        string estado = "APTO";

        if (tipo.ToLower() == "vacuna")
        {
            if (temperatura < 2 || temperatura > 8)
                estado = "DESCARTADO";
        }
        else if (tipo.ToLower() == "suero")
        {
            if (temperatura < 1 || temperatura > 15)
                estado = "DESCARTADO";
        }

        using (MySqlConnection con = new MySqlConnection(conexion))
        {
            con.Open();

            string consulta = "INSERT INTO Envios " +
                "(id_paquete, tipo, temperatura, destino, costo, estado) " +
                "VALUES (@id, @tipo, @temperatura, @destino, @costo, @estado)";

            MySqlCommand comando = new MySqlCommand(consulta, con);

            comando.Parameters.AddWithValue("@id", id);
            comando.Parameters.AddWithValue("@tipo", tipo);
            comando.Parameters.AddWithValue("@temperatura", temperatura);
            comando.Parameters.AddWithValue("@destino", destino);
            comando.Parameters.AddWithValue("@costo", costo);
            comando.Parameters.AddWithValue("@estado", estado);

            comando.ExecuteNonQuery();

            Console.WriteLine("Envio registrado correctamente.");
        }
    }

    static void MostrarEnviosAptos()
    {
        using (MySqlConnection con = new MySqlConnection(conexion))
        {
            con.Open();

            string consulta =
                "SELECT * FROM Envios WHERE estado = 'APTO'";

            MySqlCommand comando = new MySqlCommand(consulta, con);

            MySqlDataReader lector = comando.ExecuteReader();

            Console.WriteLine("\n--- ENVIOS APTOS ---");

            while (lector.Read())
            {
                Console.WriteLine("ID: " + lector["id_paquete"]);
                Console.WriteLine("Tipo: " + lector["tipo"]);
                Console.WriteLine("Temperatura: " + lector["temperatura"]);
                Console.WriteLine("Destino: " + lector["destino"]);
                Console.WriteLine("Costo: " + lector["costo"]);
                Console.WriteLine("-------------------");
            }

            lector.Close();
        }
    }

    static void Main()
    {
        RegistrarEnvio();
        MostrarEnviosAptos();
    }
}
