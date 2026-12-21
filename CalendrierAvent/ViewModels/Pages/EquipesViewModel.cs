using CalendrierAvent.Data.Data;
using CalendrierAvent.Data.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace CalendrierAvent.ViewModels.Pages
{
    public class EquipesViewModel : BaseViewModel
    {
        private readonly IEquipeDataProvider _equipeDataProvider;
        private readonly IParticipantDataProvider _participantDataProvider;
        private readonly ICaseDataProvider _caseDataProvider;

        public ObservableCollection<EquipeViewModel> Equipes { get; } = new ObservableCollection<EquipeViewModel>();

        public ObservableCollection<ParticipantViewModel> MembresEquipe { get; } = new ObservableCollection<ParticipantViewModel>();

        public ObservableCollection<ParticipantViewModel> ParticipantsSansEquipe { get; } = new ObservableCollection<ParticipantViewModel>();

        private EquipeViewModel? _equipeSelectionnee;
        /// <summary>
        /// L'équipe sélectionnée dans la liste des équipes : ses membres sont rechargés à chaque changement
        /// </summary>
        public EquipeViewModel? EquipeSelectionnee
        {
            get => _equipeSelectionnee;
            set
            {
                if (_equipeSelectionnee != value)
                {
                    _equipeSelectionnee = value;
                    RaisePropertyChanged();
                    ChargerMembres();
                }
            }
        }

        private ParticipantViewModel? _membreSelectionne;
        /// <summary>
        /// Le membre sélectionné dans la liste des membres de l'équipe
        /// </summary>
        public ParticipantViewModel? MembreSelectionne
        {
            get => _membreSelectionne;
            set
            {
                if (_membreSelectionne != value)
                {
                    _membreSelectionne = value;
                    RaisePropertyChanged();
                }
            }
        }

        private ParticipantViewModel? _participantAAssigner;

        /// <summary>
        /// Le participant sélectionné dans la liste des participants sans équipe
        /// </summary>
        public ParticipantViewModel? ParticipantAAssigner
        {
            get => _participantAAssigner;
            set
            {
                if (_participantAAssigner != value)
                {
                    _participantAAssigner = value;
                    RaisePropertyChanged();
                }
            }
        }

        /// <summary>
        /// Crée le ViewModel de la page des équipes
        /// </summary>
        /// <param name="equipeDataProvider">Le fournisseur de données des équipes</param>
        /// <param name="participantDataProvider">Le fournisseur de données des participants</param>
        /// <param name="caseDataProvider">Le fournisseur de données des cases (total des points)</param>
        public EquipesViewModel(IEquipeDataProvider equipeDataProvider, IParticipantDataProvider participantDataProvider, ICaseDataProvider caseDataProvider)
        {
            _equipeDataProvider = equipeDataProvider;
            _participantDataProvider = participantDataProvider;
            _caseDataProvider = caseDataProvider;
        }

        /// <summary>
        /// Charge les équipes avec leur total de points, les membres de l'équipe sélectionnée
        /// et les participants sans équipe. L'équipe sélectionnée reste sélectionnée.
        /// </summary>
        public void ChargerDonnees()
        {
            // On garde l'équipe sélectionnée après le rechargement
            int idEquipeSelectionnee = 0;
            if (EquipeSelectionnee != null)
            {
                idEquipeSelectionnee = EquipeSelectionnee.Id;
            }

            Equipes.Clear();
            EquipeViewModel? equipeASelectionner = null;

            List<Equipe> equipes = _equipeDataProvider.GetEquipes();
            foreach (Equipe equipe in equipes)
            {
                EquipeViewModel equipeVM = new EquipeViewModel(equipe);

                // Total de l'équipe : somme des points de ses membres
                int totalPoints = 0;
                foreach (ParticipantViewModel membre in equipeVM.Membres)
                {
                    totalPoints += _caseDataProvider.GetTotalPoints(membre.Id);
                }
                equipeVM.TotalPoints = totalPoints;

                Equipes.Add(equipeVM);

                if (equipe.Id == idEquipeSelectionnee)
                {
                    equipeASelectionner = equipeVM;
                }
            }

            EquipeSelectionnee = equipeASelectionner;
            ChargerMembres();

            ParticipantsSansEquipe.Clear();
            List<Participant> participantsSansEquipe = _participantDataProvider.GetParticipantsSansEquipe();
            foreach (Participant participant in participantsSansEquipe)
            {
                ParticipantsSansEquipe.Add(new ParticipantViewModel(participant));
            }

            ParticipantAAssigner = null;
        }

        /// <summary>
        /// Remplit la liste des membres avec ceux de l'équipe sélectionnée
        /// </summary>
        private void ChargerMembres()
        {
            // Fonction qui devrait faire apparaitre les mombres j'arriva pas à voir ou est le problème.
            // EquipeSelectionnee   Fontionne
            // MembreSelectionne    Fonctionne
            // Le débogeur montre que ça passe par dessus le la boucle.
            MembresEquipe.Clear();
            MembreSelectionne = null;

            if (EquipeSelectionnee != null)
            {
                foreach (ParticipantViewModel membre in EquipeSelectionnee.Membres)
                {
                    MembresEquipe.Add(membre);
                }
            }
        }

        /// <summary>
        /// Assigne le participant sélectionné (sans équipe) à l'équipe sélectionnée, puis recharge les données
        /// </summary>
        public void AssignerParticipant()
        {
            // J'ajoute le membre sélectionnee est ajouté à l'équipe.
            // Fonction incomplète.
            EquipeSelectionnee.Membres.Add(MembreSelectionne);
        }

        /// <summary>
        /// Retire le membre sélectionné de son équipe, puis recharge les données
        /// </summary>
        public void RetirerParticipant()
        {
            if (MembreSelectionne == null)
            {
                return;
            }

            _participantDataProvider.RetirerEquipe(MembreSelectionne.Id);
            ChargerDonnees();
        }

        /// <summary>
        /// Supprime l'équipe sélectionnée, puis recharge les données
        /// </summary>
        /// <returns>Vrai si l'équipe a été supprimée, faux si aucune équipe n'est sélectionnée ou si elle n'existe plus</returns>
        public bool SupprimerEquipe()
        {
            if (EquipeSelectionnee == null)
            {
                return false;
            }

            bool estSupprimee = _equipeDataProvider.SupprimerEquipe(EquipeSelectionnee.Id);

            if (estSupprimee)
            {
                EquipeSelectionnee = null;
                ChargerDonnees();
            }

            return estSupprimee;
        }
    }
}
