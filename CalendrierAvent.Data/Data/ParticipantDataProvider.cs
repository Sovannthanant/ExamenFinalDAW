using CalendrierAvent.Data.Models;

namespace CalendrierAvent.Data.Data
{
    public class ParticipantDataProvider : IParticipantDataProvider
    {
        private readonly CalendrierAventDbContext _context;

        /// <summary>
        /// Crée le fournisseur de données des participants
        /// </summary>
        /// <param name="context">Le contexte de la base de données</param>
        public ParticipantDataProvider(CalendrierAventDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retourne tous les participants, triés par prénom
        /// </summary>
        /// <returns>La liste des participants</returns>
        public List<Participant> GetParticipants()
        {
            return _context.Participants
                .OrderBy(p => p.Prenom)
                .ToList();
        }

        /// <summary>
        /// Retourne les participants qui ne font partie d'aucune équipe, triés par prénom
        /// </summary>
        /// <returns>La liste des participants sans équipe</returns>
        public List<Participant> GetParticipantsSansEquipe()
        {
            return _context.Participants
                .Where(p => p.EquipeId == null)
                .OrderBy(p => p.Prenom)
                .ToList();
        }

        /// <summary>
        /// Retire un participant de son équipe : sa clé étrangère (EquipeId) est mise à null.
        /// Le participant reste dans la base de données. Si le participant n'existe pas, on ne fait rien.
        /// </summary>
        /// <param name="participantId">L'identifiant du participant</param>
        public void RetirerEquipe(int participantId)
        {
            Participant? participant = _context.Participants.Find(participantId);

            if (participant != null)
            {
                // La clé étrangère est nullable : le participant n'a plus d'équipe
                participant.EquipeId = null;
                participant.Equipe = null;
                _context.SaveChanges();
            }
        }
    }
}
