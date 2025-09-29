namespace GestionVol.Models
{
    public class Avion
    {
        public int ID { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int? Capacite { get; set; }
        public string Ville { get; set; } = string.Empty;

        public ICollection<Vol> Vols { get; set; } = new List<Vol>();
    }
}
