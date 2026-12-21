namespace CalendrierAvent.Data.Models
{
    public class Participant
    {
        public int Id { get; set; }

        public string Prenom { get; set; } = string.Empty;

        public string Nom { get; set; } = string.Empty;

        // Relation 1:N avec Equipe : un participant fait partie d'au plus une équipe.
        //      Clé étrangère nullable : un participant peut être sans équipe.
        public int? EquipeId { get; set; }

        public Equipe? Equipe { get; set; }

        // TODO: Question 7 : relation N:M avec Case
        public List<Case> Cases { get; set; } = new List<Case>();
    }
}
