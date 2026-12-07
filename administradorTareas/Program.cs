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
                "3. Iniciar tarea",
                "4. Marcar tarea como completada",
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

                    // Iniciar una tarea
                    case "3":
                        IniciarTarea(tareas, totalTareas);
                        break;

                    case "4":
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
            Prioridad prioridad = LeerPrioridad();
            string respuesta = LeerTexto("¿Tiene fecha limite? (s/n): ").Trim().ToLower();

            int id = totalTareas + 1;

            Tarea nueva;

            if (respuesta == "s")
            {
                DateTime fechaLimite = LeerFecha("Fecha limite (dd/MM/yyyy): ");
                nueva = new TareaConFechaLimite(id, titulo, prioridad, fechaLimite);

            }
            else
            {
                nueva = new Tarea(id, titulo, prioridad);
            }

            tareas[totalTareas] = nueva;

            Console.WriteLine($"Tarea #{nueva.Id} agregada.");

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
            int vencidas = 0; 

            for (int i = 0; i < totalTareas; i++)
            {
                Tarea tarea = tareas[i];

                Console.WriteLine(tarea);

                if (tarea.Completado)
                {
                    hechas++;
                }

                if (tarea is TareaConFechaLimite conLimite && conLimite.EstaVencida)
                {
                    vencidas++;
                }
            }


            Console.WriteLine();
            Console.WriteLine($"Completada: {hechas} de {totalTareas}");

            if (vencidas > 0)
            {
                Console.WriteLine($"Tareas vencidas: {vencidas}");
            }

        }


        static Tarea? SeleccionarTarea(Tarea[] tareas, int totalTareas)
        {
            if (totalTareas == 0)
            {
                Console.WriteLine("No hay tareas registradas");
                return null;
            }

            int numero = LeerEntero($"Numero de tarea (1 - {totalTareas}): ");

            if (numero < 1 || numero > totalTareas)
            {
                Console.WriteLine("Numero fuera de rango");
                return null;
            }

            return tareas[numero - 1];
        }

        static void CompletarTarea(Tarea[] tareas, int totalTareas)
        {
            Tarea? tarea = SeleccionarTarea(tareas, totalTareas);

            if (tarea == null)
            {
                return;
            }

            if (tarea.Completar())
            {

                Console.WriteLine($"Tarea \"{tarea.Titulo}\" marcada comocompletada");

            }
            else
            {
                Console.WriteLine("Esta tarea ya esta completada");
            }

        }


        static void IniciarTarea(Tarea[] tareas, int totalTareas)
        {
            Tarea? tarea = SeleccionarTarea(tareas, totalTareas);

            if (tarea == null)
            {
                return;
            }
            if (tarea.Iniciar())
            {
                Console.WriteLine($"Tarea \"{tarea.Titulo}\" iniciada");
            }
            else
            {
                Console.WriteLine("Solo se pueden iniciar tareas pendientes");
            }

        }


        static void Pausar()
        {
            Console.WriteLine();
            Console.WriteLine("Pulsa cualquier tacla para continuar");
            Console.ReadKey(true);
        }

        static Prioridad LeerPrioridad()
        {
            Console.WriteLine("Prioridades disponibles: ");

            foreach (Prioridad p in Enum.GetValues<Prioridad>())
            {
                Console.WriteLine($"    [{(int)p}]. {p}");

            }

            while (true)
            {
                int valor = LeerEntero("Elige la prioridad: ");
                Prioridad prioridad= (Prioridad)valor;

                if (Enum.IsDefined(prioridad))
                {
                    return prioridad;
                }

                Console.WriteLine("Prioridad no valida intente de nuevo");
            }
        }


        static DateTime LeerFecha(string mensaje)
        {

            string texto = LeerTexto(mensaje);

            return DateTime.ParseExact(texto, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        }


    }
}
