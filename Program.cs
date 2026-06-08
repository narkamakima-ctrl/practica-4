using System;
using System.Collections.Generic;

namespace SistemaBiblioteca
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public bool Disponible { get; set; }

        public Libro(string titulo, string autor, string isbn)
        {
            Titulo = titulo;
            Autor = autor;
            ISBN = isbn;
            Disponible = true; 
        }

        public void MostrarInformacion()
        {
            string estado = Disponible ? "Disponible" : "Prestado";
            Console.WriteLine($"[{estado}] Título: {Titulo} | Autor: {Autor} | ISBN: {ISBN}");
        }

        public bool PrestarLibro()
        {
            if (Disponible)
            {
                Disponible = false;
                return true;
            }
            return false;
        }

        public void DevolverLibro()
        {
            Disponible = true;
        }
    }

    public class Usuario
    {
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public List<Libro> LibrosPrestados { get; set; }

        public Usuario(string nombre, string cedula)
        {
            Nombre = nombre;
            Cedula = cedula;
            LibrosPrestados = new List<Libro>();
        }

        public void TomarPrestado(Libro libro)
        {
            if (libro.PrestarLibro())
            {
                LibrosPrestados.Add(libro);
                Console.WriteLine($"\n¡Éxito! El libro '{libro.Titulo}' ha sido prestado a {Nombre}.");
            }
            else
            {
                Console.WriteLine($"\nLo sentimos, el libro '{libro.Titulo}' ya se encuentra prestado.");
            }
        }

        public void DevolverLibro(Libro libro)
        {
            if (LibrosPrestados.Contains(libro))
            {
                libro.DevolverLibro();
                LibrosPrestados.Remove(libro);
                Console.WriteLine($"\n¡Éxito! El libro '{libro.Titulo}' ha sido devuelto por {Nombre}.");
            }
            else
            {
                Console.WriteLine($"\nEste usuario no tiene registrado el préstamo de este libro.");
            }
        }

        public void MostrarLibrosPrestados()
        {
            Console.WriteLine($"\n--- Libros prestados a {Nombre} (Cédula: {Cedula}) ---");
            if (LibrosPrestados.Count == 0)
            {
                Console.WriteLine("No tiene libros en préstamo actualmente.");
                return;
            }
            foreach (var libro in LibrosPrestados)
            {
                Console.WriteLine($"- {libro.Titulo} (ISBN: {libro.ISBN})");
            }
        }
    }

    public class Biblioteca
    {
        public List<Libro> Libros { get; set; }
        public List<Usuario> Usuarios { get; set; }

        public Biblioteca()
        {
            Libros = new List<Libro>();
            Usuarios = new List<Usuario>();
        }

        public void AgregarLibro(Libro libro)
        {
            Libros.Add(libro);
            Console.WriteLine($"\nLibro '{libro.Titulo}' registrado exitosamente.");
        }

        public void RegistrarUsuario(Usuario usuario)
        {
            Usuarios.Add(usuario);
            Console.WriteLine($"\nUsuario '{usuario.Nombre}' registrado exitosamente.");
        }

        public void MostrarLibrosDisponibles()
        {
            Console.WriteLine("\n===== LIBROS DISPONIBLES =====");
            bool hayDisponibles = false;
            foreach (var libro in Libros)
            {
                if (libro.Disponible)
                {
                    libro.MostrarInformacion();
                    hayDisponibles = true;
                }
            }
            if (!hayDisponibles) Console.WriteLine("No hay libros disponibles en este momento.");
        }

        public Libro BuscarLibro(string isbn)
        {
            return Libros.Find(l => l.ISBN == isbn);
        }

        public Usuario BuscarUsuario(string cedula)
        {
            return Usuarios.Find(u => u.Cedula == cedula);
        }

        public void MostrarTodosLosUsuarios()
        {
            Console.WriteLine("\n===== USUARIOS REGISTRADOS =====");
            if (Usuarios.Count == 0)
            {
                Console.WriteLine("No hay usuarios registrados.");
                return;
            }
            foreach (var u in Usuarios)
            {
                Console.WriteLine($"Nombre: {u.Nombre} | Cédula: {u.Cedula} | Libros en posesión: {u.LibrosPrestados.Count}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Biblioteca miBiblioteca = new Biblioteca();
            bool salir = false;

            miBiblioteca.AgregarLibro(new Libro("El Quijote", "Miguel de Cervantes", "111"));
            miBiblioteca.AgregarLibro(new Libro("Cien Años de Soledad", "Gabriel García Márquez", "222"));
            miBiblioteca.RegistrarUsuario(new Usuario("Juan Pérez", "402-0000000-1"));
            Console.Clear();

            while (!salir)
            {
                Console.WriteLine("\n===== SISTEMA BIBLIOTECA =====");
                Console.WriteLine("1. Registrar libro");
                Console.WriteLine("2. Registrar usuario");
                Console.WriteLine("3. Prestar libro");
                Console.WriteLine("4. Devolver libro");
                Console.WriteLine("5. Mostrar libros disponibles");
                Console.WriteLine("6. Mostrar usuarios");
                Console.WriteLine("7. Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("\nIngrese el título del libro: ");
                        string titulo = Console.ReadLine();
                        Console.Write("Ingrese el autor: ");
                        string autor = Console.ReadLine();
                        Console.Write("Ingrese el ISBN: ");
                        string isbn = Console.ReadLine();

                        miBiblioteca.AgregarLibro(new Libro(titulo, autor, isbn));
                        break;

                    case "2":
                        Console.Write("\nIngrese el nombre del usuario: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Ingrese la cédula: ");
                        string cedula = Console.ReadLine();

                        miBiblioteca.RegistrarUsuario(new Usuario(nombre, cedula));
                        break;

                    case "3":
                        Console.Write("\nIngrese la cédula del usuario: ");
                        string cedulaPrestamo = Console.ReadLine();
                        Usuario usuarioPrestamo = miBiblioteca.BuscarUsuario(cedulaPrestamo);

                        if (usuarioPrestamo != null)
                        {
                            Console.Write("Ingrese el ISBN del libro a prestar: ");
                            string isbnPrestamo = Console.ReadLine();
                            Libro libroPrestamo = miBiblioteca.BuscarLibro(isbnPrestamo);

                            if (libroPrestamo != null)
                            {
                                usuarioPrestamo.TomarPrestado(libroPrestamo);
                            }
                            else
                            {
                                Console.WriteLine("\nError: Libro no encontrado.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nError: Usuario no registrado.");
                        }
                        break;

                    case "4":
                        Console.Write("\nIngrese la cédula del usuario: ");
                        string cedulaDevolucion = Console.ReadLine();
                        Usuario usuarioDevolucion = miBiblioteca.BuscarUsuario(cedulaDevolucion);

                        if (usuarioDevolucion != null)
                        {
                            Console.Write("Ingrese el ISBN del libro a devolver: ");
                            string isbnDevolucion = Console.ReadLine();
                            Libro libroDevolucion = miBiblioteca.BuscarLibro(isbnDevolucion);

                            if (libroDevolucion != null)
                            {
                                usuarioDevolucion.DevolverLibro(libroDevolucion);
                            }
                            else
                            {
                                Console.WriteLine("\nError: Libro no encontrado.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nError: Usuario no registrado.");
                        }
                        break;

                    case "5":
                        miBiblioteca.MostrarLibrosDisponibles();
                        break;

                    case "6":
                        miBiblioteca.MostrarTodosLosUsuarios();
                        break;

                    case "7":
                        salir = true;
                        Console.WriteLine("\n¡Gracias por utilizar el sistema!");
                        break;

                    default:
                        Console.WriteLine("\nOpción inválida. Por favor, intente de nuevo.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
    }
}