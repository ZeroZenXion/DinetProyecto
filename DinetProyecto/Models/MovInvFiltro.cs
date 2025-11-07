namespace DinetProyecto.Models
{
    public class MovInvFiltro
    {
        public DateTime? FechaIni {  get; set; }
        public DateTime? FechaFin { get; set; }
        public string? TipoMovimiento { get; set; }
        public string? NroDocumento { get; set; }
    }
}
