using CalendrierAvent.Data.Models;

namespace CalendrierAvent.ViewModels
{
    public class ParticipantViewModel : BaseViewModel
    {
        private readonly Participant _participant;

        /// <summary>
        /// Crée le ViewModel d'un participant
        /// </summary>
        /// <param name="participant">Le participant du modèle</param>
        public ParticipantViewModel(Participant participant)
        {
            _participant = participant;
        }

        public int Id => _participant.Id;

        public string Prenom => _participant.Prenom;

        public string Nom => _participant.Nom;

        public string NomComplet => $"{_participant.Prenom} {_participant.Nom}";
    }
}
