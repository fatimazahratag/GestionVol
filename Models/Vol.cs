using System;

namespace GestionVol.Models
{
    public class Vol
    {
        public int ID { get; set; }
        public DateTime Jour { get; set; }
        public TimeSpan HeureDep { get; set; }
        public TimeSpan HeureArr { get; set; }
        public string VilleDep { get; set; } = string.Empty;
        public string VilleArr { get; set; } = string.Empty;

        public int PiloteID { get; set; }
        public Pilote Pilote { get; set; } = null!;

        public int AvionID { get; set; }
        public Avion Avion { get; set; } = null!;
    }
}
