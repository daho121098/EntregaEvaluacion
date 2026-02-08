namespace Servicios.API.Modelo
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public int TipoId { get; set; }
        public int AplicacionId { get; set; }
        public int PrioridadId { get; set; }
        public int EstadoId { get; set; }
        public DateTime CreadoEn { get; set; }
        public DateTime? ActualizadoEn { get; set; }
        public int CreadoPor { get; set; }
        public int? AsignadoA { get; set; }
        public ICollection<Comentario> comentarios { get; set; }
    }

}
