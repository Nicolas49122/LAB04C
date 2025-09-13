using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

class Program
{
    private static string connectionString = "Data Source=LAB411-030\\SQLEXPRESS;Initial Catalog=Neptuno2025;Integrated Security=True;TrustServerCertificate=true;";

    static void Main(string[] args)
    {
        Console.WriteLine("=== SISTEMA NEPTUNO 2025 ===");
        Console.WriteLine("============================");

        bool continuar = true;

        while (continuar)
        {
            MostrarMenu();
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    MostrarProductos();
                    break;
                case "2":
                    MostrarProveedores();
                    break;
                case "3":
                    MostrarProveedoresFiltrados();
                    break;
                case "4":
                    continuar = false;
                    Console.WriteLine("Saliendo del sistema...");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente nuevamente.");
                    break;
            }

            if (continuar)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    static void MostrarMenu()
    {
        Console.WriteLine("\nMENÚ PRINCIPAL:");
        Console.WriteLine("1. Listar todos los productos");
        Console.WriteLine("2. Listar todos los proveedores");
        Console.WriteLine("3. Buscar proveedores con filtros");
        Console.WriteLine("4. Salir");
        Console.Write("Seleccione una opción: ");
    }

    static void MostrarProductos()
    {
        Console.WriteLine("\n=== LISTADO DE PRODUCTOS ===");

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("USP_Listado_Productos", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        int contador = 0;

                        Console.WriteLine("\n{0,-5} {1,-30} {2,-10} {3,-10} {4,-8}",
                                         "ID", "Producto", "Precio", "Existencia", "Categoría");
                        Console.WriteLine(new string('-', 70));

                        while (reader.Read())
                        {
                            contador++;
                            Console.WriteLine("{0,-5} {1,-30} {2,-10} {3,-10} {4,-8}",
                                reader["idproducto"],
                                TruncateString(reader["nombreProducto"].ToString(), 28),
                                reader["precioUnidad"],
                                reader["unidadesEnExistencia"],
                                reader["idCategoria"]);
                        }

                        Console.WriteLine($"\nTotal de productos: {contador}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al cargar productos: {ex.Message}");
        }
    }

    static void MostrarProveedores()
    {
        Console.WriteLine("\n=== LISTADO DE PROVEEDORES ===");

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("USP_Listado_Proveedores", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        int contador = 0;

                        Console.WriteLine("\n{0,-5} {1,-20} {2,-15} {3,-15} {4,-10}",
                                         "ID", "Empresa", "Contacto", "Ciudad", "Teléfono");
                        Console.WriteLine(new string('-', 70));

                        while (reader.Read())
                        {
                            contador++;
                            Console.WriteLine("{0,-5} {1,-20} {2,-15} {3,-15} {4,-10}",
                                reader["idProveedor"],
                                TruncateString(reader["nombreCompañia"].ToString(), 18),
                                TruncateString(reader["nombrecontacto"].ToString(), 13),
                                TruncateString(reader["ciudad"].ToString(), 13),
                                reader["telefono"]);
                        }

                        Console.WriteLine($"\nTotal de proveedores: {contador}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al cargar proveedores: {ex.Message}");
        }
    }

    static void MostrarProveedoresFiltrados()
    {
        Console.WriteLine("\n=== BÚSQUEDA DE PROVEEDORES ===");

        Console.Write("Nombre de contacto (Enter para omitir): ");
        string nombreContacto = Console.ReadLine();

        Console.Write("Ciudad (Enter para omitir): ");
        string ciudad = Console.ReadLine();

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("USP_Listado_Proveedores_Filtro", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@NombreContacto", nombreContacto ?? "");
                    command.Parameters.AddWithValue("@Ciudad", ciudad ?? "");

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        int contador = 0;

                        Console.WriteLine("\nResultados de la búsqueda:");
                        Console.WriteLine("{0,-5} {1,-20} {2,-15} {3,-15} {4,-10} {5,-10}",
                                         "ID", "Empresa", "Contacto", "Cargo", "Ciudad", "Teléfono");
                        Console.WriteLine(new string('-', 80));

                        while (reader.Read())
                        {
                            contador++;
                            Console.WriteLine("{0,-5} {1,-20} {2,-15} {3,-15} {4,-10} {5,-10}",
                                reader["idProveedor"],
                                TruncateString(reader["nombreCompañia"].ToString(), 18),
                                TruncateString(reader["nombrecontacto"].ToString(), 13),
                                TruncateString(reader["cargocontacto"].ToString(), 13),
                                TruncateString(reader["ciudad"].ToString(), 8),
                                reader["telefono"]);
                        }

                        if (contador == 0)
                        {
                            Console.WriteLine("No se encontraron proveedores con los criterios especificados.");
                        }
                        else
                        {
                            Console.WriteLine($"\nProveedores encontrados: {contador}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error en la búsqueda: {ex.Message}");
        }
    }

    static string TruncateString(string input, int maxLength)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return input.Length <= maxLength ? input : input.Substring(0, maxLength - 3) + "...";
    }
}