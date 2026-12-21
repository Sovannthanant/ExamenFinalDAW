using CalendrierAvent.Data.Models.EnumPersonnalises;

namespace CalendrierAvent.Data.Models
{
    public class Case
    {
        public int Id { get; set; }

        // Jour de décembre où la case se débloque (1 à 24)
        public int Jour { get; set; }

        public string Titre { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public TypeSurprise Type { get; set; }

        public int Points { get; set; }

        // TODO: Question 7 : relation N:M avec Participant
        public List<Participant> Participants { get; set; } = new List<Participant>();
    }
}
