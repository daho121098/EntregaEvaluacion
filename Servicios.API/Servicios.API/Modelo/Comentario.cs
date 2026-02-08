using System.Text.Json.Serialization;

namespace Servicios.API.Modelo
{
    public class Comentario
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public int UsuarioId { get; set; }
        public string Descripcion { get; set; }
        public DateTime CreadoEn { get; set; }

        [JsonIgnore]
        public Ticket? Ticket { get; set; }

    }

}
