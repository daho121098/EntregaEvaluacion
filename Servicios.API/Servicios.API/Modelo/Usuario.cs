namespace Servicios.API.Modelo
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Contrasennia { get; set; }
        public int RolId { get; set; }
        public Rol Rol { get; set; }
    }
}
