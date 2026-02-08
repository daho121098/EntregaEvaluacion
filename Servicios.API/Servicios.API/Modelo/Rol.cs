namespace Servicios.API.Modelo
{
    public class Rol
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }

        public ICollection<Usuario> usuarios { get; set; }
    }

}
