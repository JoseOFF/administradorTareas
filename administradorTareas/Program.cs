using System.Globalization;

namespace administradorTareas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // permite que la consola muestre caracteres especiales como acentos y Ñ
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            const string NombreApp = "Administrador de tareas";
            const int MaxTareas = 10;

            Tarea[] tareas = new Tarea[MaxTareas];


            int totalTareas = 0;

            string[] opcionesMenu =
            {
                "1. Agregar tarea",
                "2. Listar tareas",
                "3. Marcar tarea como completada",
                "0. Salir"
            };

            string opcion;

            do
            {
                MostrarMenu(NombreApp, opcionesMenu);
                opcion = LeerTexto("Elije una opcion: ");
                Console.WriteLine();

                switch (opcion)
                {
                    // Agregar tarea
                    case "1":
                        totalTareas = AgregarTarea(tareas, totalTareas);
                        break;

                    // Listar tareas
                    case "2":
                        ListarTareas(tareas, totalTareas);
                        break;

                    // Marcar tarea como completada
                    case "3":
                        CompletarTarea(tareas, totalTareas);
                        break;

                    case "0":
                        Console.WriteLine("Hasta luego!");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida");
                        break;

                }

                if (opcion != "0")
                {
                    Pausar();
                }


            } while (opcion != "0");

        }

        static void MostrarMenu(string nombreApp, string[] opciones)
        {
            Console.Clear();
            Console.WriteLine($"=== {nombreApp} ===");
            foreach (String linea in opciones)
            {
                Console.WriteLine(linea);
            }

        }

        static string LeerTexto(string mensaje)
        {
            Console.WriteLine(mensaje);
            return Console.ReadLine() ?? "";
        }

        static int LeerEntero(string mensaje)
        {
            string texto = LeerTexto(mensaje);
            return int.Parse(texto);
        }

        static int AgregarTarea(Tarea[] tareas, int totalTareas)
        {
            if (totalTareas >= tareas.Length)
            {
                Console.WriteLine("Ya no hay espacio para agregar mas tareas");
                return totalTareas;
            }

            string titulo = LeerTexto("Titulo: ");
            int prioridad = LeerEntero("Prioridad (1-Baja, 2-Media, 3-Alta): ");

            Tarea nueva = new Tarea(totalTareas + 1, titulo, prioridad);
            tareas[totalTareas] = nueva;

            Console.WriteLine($"Tarea #{nueva.Id} agregada");

            return totalTareas + 1;

        }

        static void ListarTareas(Tarea[] tareas, int totalTareas)
        {
            if (totalTareas == 0)
            {
                Console.WriteLine("No hay tareas registradas");
                return;
            }

            int hechas = 0;

            for (int i = 0; i < totalTareas; i++)
            {
                Console.WriteLine(tareas[i].ObtenerResumen());

                if (tareas[i].Completada)
                {
                    hechas++;
                }
            }


            Console.WriteLine();
            Console.WriteLine($"Completada: {hechas} de {totalTareas}");

        }

        static void CompletarTarea(Tarea[] tareas, int totalTareas)
        {
            if (totalTareas == 0)
            {
                Console.WriteLine("No hay tareas registradas");
                return;
            }

            int numero = LeerEntero($"Numero de tareas (1 - {totalTareas}): ");

            if (numero < 1 || numero > totalTareas)
            {
                Console.WriteLine("Numero fuera del rango");
            }

            Tarea tarea = tareas[numero - 1];

            if (tarea.Completar())
            {
                Console.WriteLine($"Tarea #{tarea.Id} marcada como completada");
            }
            else
            {
                Console.WriteLine("Esta tarea ya esta completada");
            }


        }


        static void Pausar()
        {
            Console.WriteLine();
            Console.WriteLine("Pulsa cualquier tacla para continuar");
            Console.ReadKey(true);
        }


    }
}
