using System;

namespace Struct
{
    struct Persona
    {
        public int Matricula;
        public string Nombre;
        public char Grupo;
        public int Grado;
        public string Carrera;
        public int Edad;
        public float Promedio;
        public string Telefono;
        public string Domicilio;
    }

    public static class Program
    {
        public static void Main()
        {
            Persona[] alumnos = new Persona[100];

            int cantidad = 0;
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("===== MENU =====");
                Console.WriteLine("1. Agregar alumno");
                Console.WriteLine("2. Eliminar alumno");
                Console.WriteLine("3. Imprimir alumnos");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opcion: ");

                while (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Error: tipo de dato no compatible.");
                    Console.Write("Seleccione una opcion: ");
                }

                switch (opcion)
                {
                    case 1:

                        Console.Clear();

                        Console.WriteLine("===== AGREGAR ALUMNO =====");

                        Console.Write("Matricula: ");

                        while (!int.TryParse(Console.ReadLine(), out alumnos[cantidad].Matricula))
                        {
                            Console.WriteLine("Error: ingrese solo numeros.");
                            Console.Write("Matricula: ");
                        }

                        Console.Write("Nombre: ");
                        alumnos[cantidad].Nombre = Console.ReadLine();

                        Console.Write("Grupo: ");

                        while (!char.TryParse(Console.ReadLine(), out alumnos[cantidad].Grupo))
                        {
                            Console.WriteLine("Error: ingrese solo una letra.");
                            Console.Write("Grupo: ");
                        }

                        Console.Write("Grado: ");

                        while (!int.TryParse(Console.ReadLine(), out alumnos[cantidad].Grado))
                        {
                            Console.WriteLine("Error: ingrese solo numeros.");
                            Console.Write("Grado: ");
                        }

                        Console.Write("Carrera: ");
                        alumnos[cantidad].Carrera = Console.ReadLine();

                        Console.Write("Edad: ");

                        while (!int.TryParse(Console.ReadLine(), out alumnos[cantidad].Edad))
                        {
                            Console.WriteLine("Error: ingrese solo numeros.");
                            Console.Write("Edad: ");
                        }

                        Console.Write("Promedio: ");

                        while (!float.TryParse(Console.ReadLine(), out alumnos[cantidad].Promedio))
                        {
                            Console.WriteLine("Error: ingrese un numero decimal.");
                            Console.Write("Promedio: ");
                        }

                        Console.Write("Telefono: ");
                        alumnos[cantidad].Telefono = Console.ReadLine();

                        Console.Write("Domicilio: ");
                        alumnos[cantidad].Domicilio = Console.ReadLine();

                        cantidad++;

                        Console.WriteLine("\nAlumno agregado correctamente.");
                        Console.ReadKey();

                        break;

                    case 2:

                        Console.Clear();

                        Console.WriteLine("===== ELIMINAR ALUMNO =====");

                        int matriculaEliminar;

                        Console.Write("Ingrese la matricula a eliminar: ");

                        while (!int.TryParse(Console.ReadLine(), out matriculaEliminar))
                        {
                            Console.WriteLine("Error: ingrese solo numeros.");
                            Console.Write("Ingrese la matricula a eliminar: ");
                        }

                        bool encontrado = false;

                        for (int i = 0; i < cantidad; i++)
                        {
                            if (alumnos[i].Matricula == matriculaEliminar)
                            {
                                for (int j = i; j < cantidad - 1; j++)
                                {
                                    alumnos[j] = alumnos[j + 1];
                                }

                                cantidad--;
                                encontrado = true;

                                Console.WriteLine("\nAlumno eliminado correctamente.");
                                break;
                            }
                        }

                        if (!encontrado)
                        {
                            Console.WriteLine("\nAlumno no encontrado.");
                        }

                        Console.ReadKey();

                        break;

                    case 3:

                        Console.Clear();

                        Console.WriteLine("===== LISTA DE ALUMNOS =====");

                        if (cantidad == 0)
                        {
                            Console.WriteLine("No hay alumnos registrados.");
                        }
                        else
                        {
                            for (int i = 0; i < cantidad; i++)
                            {
                                Console.WriteLine("\n===== ALUMNO #" + (i + 1) + " =====");
                                Console.WriteLine("Matricula: " + alumnos[i].Matricula);
                                Console.WriteLine("Nombre: " + alumnos[i].Nombre);
                                Console.WriteLine("Grupo: " + alumnos[i].Grupo);
                                Console.WriteLine("Grado: " + alumnos[i].Grado);
                                Console.WriteLine("Carrera: " + alumnos[i].Carrera);
                                Console.WriteLine("Edad: " + alumnos[i].Edad);
                                Console.WriteLine("Promedio: " + alumnos[i].Promedio);
                                Console.WriteLine("Telefono: " + alumnos[i].Telefono);
                                Console.WriteLine("Domicilio: " + alumnos[i].Domicilio);
                            }
                        }

                        Console.ReadKey();

                        break;

                    case 4:

                        Console.Clear();
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:

                        Console.WriteLine("Opcion invalida.");
                        Console.ReadKey();

                        break;
                }

            } while (opcion != 4);
        }
    }
}