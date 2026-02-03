namespace PracticaFinalCRUD.Models
{
    public class ResumenPlantilla
    {
        public int Personas { get; set; }
        public int MaximoSalario { get; set; }
        public int MinimoSalario { get; set; }
        public double MediaSalarial { get; set; }
        public List<Plantilla> Plantillas { get; set; }
    }
}
