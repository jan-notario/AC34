using System;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace GestorLibrosSQLite
{
    class Program
    {
        private const string ConnectionString = "Data Source=biblioteca.db";

        static void Main(string[] args)
        {
            InicializarBaseDeDatos();

            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("        GESTOR DE LIBROS (SQLITE)        ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Crear registro (Anadir libro)");
                Console.WriteLine("2. Listar registros (Ver todos)");
                Console.WriteLine("3. Buscar registros por Nombre (Titulo)");
                Console.WriteLine("4. Actualizar registros");
                Console.WriteLine("5. Eliminar registro");
                Console.WriteLine("6. Salir");
                Console.WriteLine("========================================");
                Console.Write("Selecciona una opcion: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        CrearLibro();
                        break;
                    case "2":
                        ListarLibros();
                        break;
                    case "3":
                        BuscarLibroPorTitulo();
                        break;
                    case "4":
                        ActualizarLibro();
                        break;
                    case "5":
                        EliminarLibro();
                        break;
                    case "6":
                        salir = true;
                        Console.WriteLine("Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("Opcion no valida. Presiona cualquier tecla para continuar.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void InicializarBaseDeDatos()
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Libros (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Titulo TEXT NOT NULL,
                        Autor TEXT NOT NULL,
                        Fecha TEXT NOT NULL
                    );";
                
                using (var command = new SqliteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void CrearLibro()
        {
            Console.Clear();
            Console.WriteLine("--- ANADIR NUEVO LIBRO ---");
            
            Console.Write("Titulo: ");
            string titulo = Console.ReadLine();
            
            Console.Write("Autor: ");
            string autor = Console.ReadLine();
            
            Console.Write("Fecha de publicacion (ej. AAAA-MM-DD o ano): ");
            string fecha = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(autor))
            {
                Console.WriteLine("El titulo y el autor no pueden estar vacios. Registro cancelado.");
                Console.ReadKey();
                return;
            }

            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                string insertQuery = "INSERT INTO Libros (Titulo, Autor, Fecha) VALUES (@Titulo, @Autor, @Fecha);";
                
                using (var command = new SqliteCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@Titulo", titulo);
                    command.Parameters.AddWithValue("@Autor", autor);
                    command.Parameters.AddWithValue("@Fecha", fecha);
                    
                    command.ExecuteNonQuery();
                    Console.WriteLine("Libro guardado correctamente!");
                }
            }
            Console.WriteLine("Presiona cualquier tecla para volver al menu.");
            Console.ReadKey();
        }

        private static void ListarLibros()
        {
            Console.Clear();
            Console.WriteLine("--- LISTA DE LIBROS ALMACENADOS ---");

            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                string selectQuery = "SELECT Id, Titulo, Autor, Fecha FROM Libros;";

                using (var command = new SqliteCommand(selectQuery, connection))
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.HasRows)
                    {
                        Console.WriteLine("No hay ningun libro registrado en la base de datos.");
                    }
                    else
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"ID: {reader.GetInt32(0)} | Titulo: {reader.GetString(1)} | Autor: {reader.GetString(2)} | Fecha: {reader.GetString(3)}");
                        }
                    }
                }
            }
            Console.WriteLine("Presiona cualquier tecla para volver al menu.");
            Console.ReadKey();
        }

        private static void BuscarLibroPorTitulo()
        {
            Console.Clear();
            Console.WriteLine("--- BUSCAR LIBRO POR TITULO ---");
            Console.Write("Introduce el titulo (o parte de el) a buscar: ");
            string busqueda = Console.ReadLine();

            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                string searchQuery = "SELECT Id, Titulo, Autor, Fecha FROM Libros WHERE Titulo LIKE @Busqueda;";

                using (var command = new SqliteCommand(searchQuery, connection))
                {
                    command.Parameters.AddWithValue("@Busqueda", "%" + busqueda + "%");

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            Console.WriteLine("No se encontraron libros que coincidan con la busqueda.");
                        }
                        else
                        {
                            Console.WriteLine("Resultados encontrados:");
                            while (reader.Read())
                            {
                                Console.WriteLine($"ID: {reader.GetInt32(0)} | Titulo: {reader.GetString(1)} | Autor: {reader.GetString(2)} | Fecha: {reader.GetString(3)}");
                            }
                        }
                    }
                }
            }
            Console.WriteLine("Presiona cualquier tecla para volver al menu.");
            Console.ReadKey();
        }

        private static void ActualizarLibro()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR LIBRO ---");
            Console.Write("Introduce el ID del libro que deseas actualizar: ");
            
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID no valido.");
                Console.ReadKey();
                return;
            }

            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                
                string checkQuery = "SELECT Titulo, Autor, Fecha FROM Libros WHERE Id = @Id;";
                string tituloActual = "", autorActual = "", fechaActual = "";
                bool existe = false;

                using (var checkCommand = new SqliteCommand(checkQuery, connection))
                {
                    checkCommand.Parameters.AddWithValue("@Id", id);
                    using (var reader = checkCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            existe = true;
                            tituloActual = reader.GetString(0);
                            autorActual = reader.GetString(1);
                            fechaActual = reader.GetString(2);
                        }
                    }
                }

                if (!existe)
                {
                    Console.WriteLine("No se encontro ningun libro con ese ID.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"Valores actuales -> Titulo: {tituloActual} | Autor: {autorActual} | Fecha: {fechaActual}");
                
                Console.Write("Nuevo Titulo (deja en blanco para mantener el actual): ");
                string nuevoTitulo = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nuevoTitulo)) nuevoTitulo = tituloActual;

                Console.Write("Nuevo Autor (deja en blanco para mantener el actual): ");
                string nuevoAutor = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nuevoAutor)) nuevoAutor = autorActual;

                Console.Write("Nueva Fecha (deja en blanco para mantener la actual): ");
                string nuevaFecha = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nuevaFecha)) nuevaFecha = fechaActual;

                string updateQuery = "UPDATE Libros SET Titulo = @Titulo, Autor = @Autor, Fecha = @Fecha WHERE Id = @Id;";
                using (var updateCommand = new SqliteCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@Titulo", nuevoTitulo);
                    updateCommand.Parameters.AddWithValue("@Autor", nuevoAutor);
                    updateCommand.Parameters.AddWithValue("@Fecha", nuevaFecha);
                    updateCommand.Parameters.AddWithValue("@Id", id);

                    updateCommand.ExecuteNonQuery();
                    Console.WriteLine("Libro actualizado correctamente!");
                }
            }
            Console.WriteLine("Presiona cualquier tecla para volver al menu.");
            Console.ReadKey();
        }

        private static void EliminarLibro()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR LIBRO ---");
            Console.Write("Introduce el ID del libro que deseas borrar: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID no valido.");
                Console.ReadKey();
                return;
            }

            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                string deleteQuery = "DELETE FROM Libros WHERE Id = @Id;";

                using (var command = new SqliteCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    int filasAfectadas = command.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        Console.WriteLine("Libro eliminado correctamente de la base de datos!");
                    }
                    else
                    {
                        Console.WriteLine("No se encontro ningun libro con ese ID.");
                    }
                }
            }
            Console.WriteLine("Presiona cualquier tecla para volver al menu.");
            Console.ReadKey();
        }
    }
}