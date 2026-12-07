
namespace administradorTareas
{
    public class TareaConFechaLimite : Tarea
    {
        public DateTime FechaLimite { get; set; }

        public bool EstaVencida => !Completado && DateTime.Now > FechaLimite.Date;

        public int DiasRestantes => (FechaLimite.Date - DateTime.Now.Date).Days;

        public TareaConFechaLimite (int id, string titulo, Prioridad prioridad, DateTime fechaLimite) : base (id, titulo, prioridad)
        {
            fechaLimite = fechaLimite;
        }

        public override string ObtenerResumen()
        {
            string resumenBase = base.ObtenerResumen();

            return $"{resumenBase} | Limite: {FormatearFecha(FechaLimite)} {ObtenerAvisoFecha ()}";

        }

        private string ObtenerAvisoFecha()
        {
            if (Completado)
            {
                return "";
            }

            if (EstaVencida)
            {
                return "(VENCIDA)";
            }

            if (DiasRestantes == 0 )
            {
                return "(Vence hoy)";
            }

            return $"({DiasRestantes} días restantes)";
        }

    }
}
