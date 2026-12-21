using CalendrierAvent.Data.Models;

namespace CalendrierAvent.Data.Data
{
    public interface IParticipantDataProvider
    {
        /// <summary>
        /// Retourne tous les participants, triés par prénom
        /// </summary>
        List<Participant> GetParticipants();

        /// <summary>
        /// Retourne les participants qui ne font partie d'aucune équipe, triés par prénom
        /// </summary>
        List<Participant> GetParticipantsSansEquipe();

        /// <summary>
        /// Retire un participant de son équipe. Le participant reste dans la base de données.
        /// </summary>
        void RetirerEquipe(int participantId);
    }
}
