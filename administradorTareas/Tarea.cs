

namespace administradorTareas
{
    public class Tarea
    {
        // campo privado
        private string _titulo = "";

        // propiedades
        public int Id { get; }

        public string Titulo
        {
            get => _titulo;
            set => _titulo = string.IsNullOrWhiteSpace(value) ? "(sin titulo)" : value.Trim();
        }

        public Prioridad Prioridad { get; set; }

        public Estado Estado { get; private set; }

        public bool Completado => Estado == Estado.Completado;

        public DateTime FechaCreacion { get; }

        // constructor

        public Tarea(int id, string titulo, Prioridad prioridad)
        {
            id = id;
            Titulo = titulo;
            Prioridad = prioridad;
            Estado = Estado.Pendiete;
            FechaCreacion = DateTime.Now;

        }

        // metodos

        public bool Iniciar()
        {
            if (Estado != Estado.Pendiete)
            {
                return false;
            }

            Estado = Estado.EnProceso;
            return true;

        }

        public bool Completar()
        {
            if (Completado)
            {
                return false;
            }
            
            Estado = Estado.Completado;
            return true;

        }

        public virtual string ObtenerResumen()
        {
            return $"[{Id}] {Titulo} - Prioridad: {Prioridad} - Estado: {Estado} - Creada el: {FormatearFecha(FechaCreacion)}";
        }

        private string ObtenerSimboloEstado() => Estado switch
        {
            Estado.Pendiete => "[ ]",
            Estado.EnProceso => "[~]",
            Estado.Completado => "[X]",
            _ => "[?]"
        };

        private string ObtenerTextoEstado() => Estado switch
        {
            Estado.Pendiete => "Pendiente",
            Estado.EnProceso => "En Proceso",
            Estado.Completado => "Completada",
            _ => "Desconocido"
        };

        protected string FormatearFecha (DateTime fecha) => fecha.ToString("dd/MM/yyyy");

        public override string ToString() => ObtenerResumen();

    }
}
