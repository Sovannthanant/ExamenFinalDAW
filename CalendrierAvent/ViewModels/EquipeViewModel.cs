using CalendrierAvent.Data.Data;
using CalendrierAvent.Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace CalendrierAvent.ViewModels
{
    public class EquipeViewModel : BaseViewModel
    {
        // J'amène la base de données.
        private readonly IEquipeDataProvider _equipeDateProvider;
        private readonly Equipe _equipe;

        public List<EquipeViewModel> Equipes { get; } = new List<EquipeViewModel>();

        /// <summary>
        /// Crée le ViewModel d'une équipe et de ses membres, triés par prénom
        /// </summary>
        /// <param name="equipe">L'équipe du modèle, avec ses participants (Include)</param>
        public EquipeViewModel(Equipe equipe)
        {
            _equipe = equipe;

            Membres = new List<ParticipantViewModel>();
            foreach (Participant participant in equipe.Participants.OrderBy(p => p.Prenom))
            {
                Membres.Add(new ParticipantViewModel(participant));
            }
        }

        public int Id => _equipe.Id;

        public string Nom => _equipe.Nom;

        public List<ParticipantViewModel> Membres { get; }

        // Ça doit être la raison pourquoi les équipes on toujouts 0 participant et 0 points.
        public string NombreParticipantsTexte => $"{Membres.Count} participant(s)";

        private int _totalPoints;

        /// <summary>
        /// Total des points des cases ouvertes par les membres de l'équipe (calculé par EquipesViewModel)
        /// </summary>
        public int TotalPoints
        {
            get => _totalPoints;
            set
            {
                if (_totalPoints != value)
                {
                    _totalPoints = value;
                    RaisePropertyChanged();
                }
            }
        }
    }
}
