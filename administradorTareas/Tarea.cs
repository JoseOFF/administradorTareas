

namespace administradorTareas
{
    public class Tarea
    {
        // compo privado titulu
        private string _titulo;

        // propiedades
        public int Id { get; }

        public string Titulo
        {
            get => _titulo;
            set => _titulo = string.IsNullOrWhiteSpace(value) ? "(sin titulo)" : value.Trim();
        }

        public int Prioridad { get; set; }  

        public bool Completada { get; private set; }

        public DateTime FechaDeCreacion { get; }

        // constructor
        public Tarea(int id, string titulo, int prioridad)
        {
            Id = id;
            Titulo = titulo;
            Prioridad = prioridad;
            Completada = false; // Inicialmente la tarea no está completada
            FechaDeCreacion = DateTime.Now; // Establecer la fecha de creación al momento de crear la tarea

        }

        // metodos
        public bool Completar()
        {
            if (Completada)
            {
                return false; // la tarea ya está completada

            }

            Completada = true;
            return true; // la tarea se completó correctamente

        }

        public string ObtenerResumen()
        {
            string status = Completada ? "[X]" : "[ ]";
            return $"{status} {Titulo} (Prioridad: {Prioridad}) - Creada el: {FechaDeCreacion}";

        }

        private string ObtenerTextoPrioridad() => Prioridad switch
        {
            1 => "Baja",
            2 => "Media",
            3 => "Alta",
            _ => "Desconocida"
        };

    }
}
