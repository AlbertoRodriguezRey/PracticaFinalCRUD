namespace PracticaFinalCRUD.Models
{
    public class DetalleUsuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string Imagen { get; set; }
        public string NombreCurso { get; set; }
        public List<InscripcionDetalle> Inscripciones { get; set; }
    }

    public class InscripcionDetalle
    {
        public string NombreActividad { get; set; }
        public DateTime FechaInscripcion { get; set; }
        public bool QuiereSerCapitan { get; set; }
    }
}
