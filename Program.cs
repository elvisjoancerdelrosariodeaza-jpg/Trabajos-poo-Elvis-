using System;
using System.Collections.Generic;

class Program
{
    // Diccionario para guardar el inventario
    // Clave: nombre del medicamento
    // Valor: cantidad disponible
    static Dictionary<string, int> inventario = new Dictionary<string, int>();

    // Diccionario para guardar los precios
    static Dictionary<string, double> precios = new Dictionary<string, double>();

    // Variable para guardar el total vendido
    static double totalVentas = 0;

    static void Main(string[] args)
    {
        // Medicamentos iniciales
        inventario.Add("Acetaminofen", 20);
        precios.Add("Acetaminofen", 25);

        inventario.Add("Ibuprofeno", 15);
        precios.Add("Ibuprofeno", 35);

        inventario.Add("Amoxicilina", 10);
        precios.Add("Amoxicilina", 120);

        inventario.Add("Loratadina", 18);
        precios.Add("Loratadina", 45);

        int opcion;

        // Bucle principal
        do
        {
            Console.WriteLine("\n--- SISTEMA DE INVENTARIO ---");
            Console.WriteLine("1. Registrar medicamento");
            Console.WriteLine("2. Consultar inventario");
            Console.WriteLine("3. Vender medicamento");
            Console.WriteLine("4. Mostrar total de ventas");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    RegistrarMedicamento();
                    break;
                case 2:
                    ConsultarInventario();
                    break;
                case 3:
                    VenderMedicamento();
                    break;
                case 4:
                    MostrarTotalVentas();
                    break;
            }

        } while (opcion != 5);
    }

    // Función para registrar medicamentos
    static void RegistrarMedicamento()
    {
        Console.Write("Nombre del medicamento: ");
        string nombre = Console.ReadLine();

        if (inventario.ContainsKey(nombre))
        {
            Console.WriteLine("El medicamento ya existe.");
            return;
        }

        Console.Write("Cantidad: ");
        int cantidad = int.Parse(Console.ReadLine());

        Console.Write("Precio: ");
        double precio = double.Parse(Console.ReadLine());

        inventario.Add(nombre, cantidad);
        precios.Add(nombre, precio);

        Console.WriteLine("---Medicamento registrado correctamente.---");
    }

    // Función para mostrar el inventario
    static void ConsultarInventario()
    {
        Console.WriteLine("\nINVENTARIO ACTUAL");

        foreach (var medicamento in inventario)
        {
            Console.WriteLine(
                medicamento.Key +
                " | Cantidad: " + medicamento.Value +
                " | Precio: " + precios[medicamento.Key]
            );
        }
    }

    // Función para vender medicamentos
    static void VenderMedicamento()
    {
        Console.Write("Nombre del medicamento a vender: ");
        string nombre = Console.ReadLine();

        if (!inventario.ContainsKey(nombre))
        {
            Console.WriteLine("---El medicamento no existe.---");
            return;
        }

        Console.Write("Cantidad a vender: ");
        int cantidad = int.Parse(Console.ReadLine());

        if (cantidad > inventario[nombre])
        {
            Console.WriteLine("No hay suficiente stock.");
            return;
        }

        inventario[nombre] -= cantidad;
        double venta = cantidad * precios[nombre];
        totalVentas += venta;

        Console.WriteLine(" --- Venta realizada. Total: ---" + venta);
    }

    // Función para mostrar el total de ventas
    static void MostrarTotalVentas()
    {
        Console.WriteLine("--- Total vendido en el día: ---" + totalVentas);
    }
}
