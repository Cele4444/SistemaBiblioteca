using AccesoDatos.Data;
using AccesoDatos.Models;
using AccesoDatos.Repositories;
using Microsoft.EntityFrameworkCore;

using BibliotecaContext contexto = new BibliotecaContext();

contexto.Database.Migrate();

RepositorioGenerico<Autor> repositorioAutores =
    new RepositorioGenerico<Autor>(contexto);

RepositorioGenerico<Libro> repositorioLibros =
    new RepositorioGenerico<Libro>(contexto);

int opcion = -1;

while (opcion != 0)
{
    Console.WriteLine();
    Console.WriteLine("SISTEMA DE BIBLIOTECA");
    Console.WriteLine("1. Alta Autor");
    Console.WriteLine("2. Alta Libro");
    Console.WriteLine("3. Ver Libros");
    Console.WriteLine("0. Salir");
    Console.Write("Seleccione una opción: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
    {
        opcion = -1;
    }

    switch (opcion)
    {
        case 1:
            Console.Write("Ingrese el nombre del autor: ");
            string nombreAutor = Console.ReadLine() ?? "";

            Autor nuevoAutor = new Autor
            {
                Nombre = nombreAutor
            };

            repositorioAutores.Agregar(nuevoAutor);
            Console.WriteLine("Autor registrado correctamente.");
            break;

        case 2:
            List<Autor> autores = repositorioAutores.ObtenerTodos();

            if (autores.Count == 0)
            {
                Console.WriteLine("Primero debe registrar un autor.");
                break;
            }

            Console.WriteLine("Autores disponibles:");

            foreach (Autor autor in autores)
            {
                Console.WriteLine($"{autor.Id}. {autor.Nombre}");
            }

            Console.Write("Seleccione el Id del autor: ");

            if (!int.TryParse(Console.ReadLine(), out int autorId))
            {
                Console.WriteLine("El Id ingresado no es válido.");
                break;
            }

            Autor? autorSeleccionado =
                repositorioAutores.ObtenerPorId(autorId);

            if (autorSeleccionado == null)
            {
                Console.WriteLine("No se encontró el autor.");
                break;
            }

            Console.Write("Ingrese el título del libro: ");
            string titulo = Console.ReadLine() ?? "";

            Console.Write("Ingrese el año de publicación: ");

            if (!int.TryParse(Console.ReadLine(), out int anio))
            {
                Console.WriteLine("El año ingresado no es válido.");
                break;
            }

            Libro nuevoLibro = new Libro
            {
                Titulo = titulo,
                AnioPublicacion = anio,
                AutorId = autorSeleccionado.Id
            };

            repositorioLibros.Agregar(nuevoLibro);
            Console.WriteLine("Libro registrado correctamente.");
            break;

        case 3:
            List<Libro> libros =
                repositorioLibros.ObtenerTodosCon("Autor");

            if (libros.Count == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                break;
            }

            Console.WriteLine("Libros registrados:");

            foreach (Libro libro in libros)
            {
                Console.WriteLine(
                    $"{libro.Id}. {libro.Titulo} - " +
                    $"{libro.AnioPublicacion} - {libro.Autor.Nombre}"
                );
            }

            break;

        case 0:
            Console.WriteLine("Programa finalizado.");
            break;

        default:
            Console.WriteLine("La opción ingresada no es válida.");
            break;
    }
}