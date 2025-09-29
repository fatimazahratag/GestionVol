namespace GestionVol.Models
{
    public class Pilote
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Ville { get; set; } = string.Empty;
        public string Tel { get; set; } = string.Empty;
        public int CodePostal { get; set; }
        public decimal Salaire { get; set; }

        public ICollection<Vol> Vols { get; set; } = new List<Vol>();
    }
}
