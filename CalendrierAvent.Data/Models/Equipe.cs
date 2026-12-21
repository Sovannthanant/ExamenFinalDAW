namespace CalendrierAvent.Data.Models
{
    public class Equipe
    {
        public int Id { get; set; }

        public string Nom { get; set; } = string.Empty;

        // Relation 1:N : les participants de l'équipe. Peut être vide, mais pas nulle.
        public List<Participant> Participants { get; set; } = new List<Participant>();
    }
}
