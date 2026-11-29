namespace VacunaSalud.Models
{
    public class ReporteVacunacionViewModel
    {
        // Filtros
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public int? VacunaId { get; set; }

        // Para llenar la lista desplegable
        public List<Vacuna> Vacunas { get; set; } = new();

        // Resultados
        public int TotalAplicaciones { get; set; }
        public int PacientesAtendidos { get; set; }
        public List<ResumenVacuna> PorVacuna { get; set; } = new();
        public List<AplicacionVacuna> ProximasDosis { get; set; } = new();
    }

    public class ResumenVacuna
    {
        public string Vacuna { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }
}