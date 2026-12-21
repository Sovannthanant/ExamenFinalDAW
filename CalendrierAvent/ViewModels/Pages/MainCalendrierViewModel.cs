using CalendrierAvent.Data.Data;
using CalendrierAvent.Data.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace CalendrierAvent.ViewModels.Pages
{
    public class MainCalendrierViewModel : BaseViewModel
    {
        private readonly ICaseDataProvider _caseDataProvider;
        private readonly IParticipantDataProvider _participantDataProvider;

        public List<ParticipantViewModel> Participants { get; } = new List<ParticipantViewModel>();

        public ObservableCollection<CaseCalendrierViewModel> Cases { get; } = new ObservableCollection<CaseCalendrierViewModel>();

        private ParticipantViewModel? _participantSelectionne;

        /// <summary>
        /// Le participant choisi : les cases sont rechargées à chaque changement
        /// </summary>
        public ParticipantViewModel? ParticipantSelectionne
        {
            get => _participantSelectionne;
            set
            {
                if (_participantSelectionne != value)
                {
                    _participantSelectionne = value;
                    RaisePropertyChanged();
                    ChargerCases();
                }
            }
        }

        private DateTimeOffset? _dateDuJour = DateTimeOffset.Now;

        /// <summary>
        /// Date choisie dans le CalendarDatePicker : permet de tester le calendrier à n'importe quelle date
        /// </summary>
        public DateTimeOffset? DateDuJour
        {
            get => _dateDuJour;
            set
            {
                if (_dateDuJour != value)
                {
                    _dateDuJour = value;
                    RaisePropertyChanged();
                    ChargerCases();
                }
            }
        }

        private int _totalPoints;

        /// <summary>
        /// Total des points du participant sélectionné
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

        /// <summary>
        /// Crée le ViewModel de la page du calendrier
        /// </summary>
        /// <param name="caseDataProvider">Le fournisseur de données des cases</param>
        /// <param name="participantDataProvider">Le fournisseur de données des participants</param>
        public MainCalendrierViewModel(ICaseDataProvider caseDataProvider, IParticipantDataProvider participantDataProvider)
        {
            _caseDataProvider = caseDataProvider;
            _participantDataProvider = participantDataProvider;
        }

        /// <summary>
        /// Charge les participants, puis les cases du calendrier
        /// </summary>
        public void ChargerDonnees()
        {
            Participants.Clear();
            List<Participant> participants = _participantDataProvider.GetParticipants();
            foreach (Participant participant in participants)
            {
                Participants.Add(new ParticipantViewModel(participant));
            }

            ChargerCases();
        }

        /// <summary>
        /// Charge les cases avec leur état à la date choisie, puis le total des points du participant sélectionné
        /// </summary>
        public void ChargerCases()
        {
            // Vide les données et les recharge.
            Cases.Clear();
            DateTime date = GetDateChoisie();

            // Prend les cases de la base de données.
            List<Case> cases = _caseDataProvider.GetCases();
            foreach (Case uneCase in cases)
            {
                CaseCalendrierViewModel caseVM = new CaseCalendrierViewModel(uneCase);
                Cases.Add(caseVM);
            }

            // Cases déjà ouvertes par le participant sélectionné et total de ses points
            if (ParticipantSelectionne == null)
            {
                TotalPoints = 0;
                return;
            }

            // Q2. Je pense que le problème est ici.
            // J'arrive pas à dépanner cette erreur.
            List<int> idsCasesOuvertes = _caseDataProvider.GetIdsCasesOuvertes(ParticipantSelectionne.Id);
            foreach (CaseCalendrierViewModel caseOuverte in Cases)
            {
                caseOuverte.EstOuverte = true; // idsCasesOuvertes.Contains(caseOuverte.Id);
            }

            TotalPoints = _caseDataProvider.GetTotalPoints(ParticipantSelectionne.Id);
        }

        /*
            Q8. Documentation
            Fonction retourne un bool true ou false. Dans son paramètre, on met caseVM (CaseViewModel).
            Si le participantSeclectionnee est null, on retourne false, car on peut pas ouvrir une case.
            Si la case (CaseViewModel) est bloquer à cause de la date, elle ne peut pas être ouverte.
            Un bool est déclaré, il est true si l'il y'a une ParticipantSelectionne ouvre un case valide.
            Si la case (CaseViewModel) est true, la case.EstOuvert devient true et con calcule les poites
                totals.
            Si la case est ouverte, on retourne true à la fin.
         */
        public bool OuvrirCase(CaseCalendrierViewModel caseVM)
        {
            if (ParticipantSelectionne == null)
            {
                return false;
            }

            // Une case verrouillée ne peut pas être ouverte
            if (!caseVM.EstDebloquee)
            {
                return false;
            }

            bool estOuverte = _caseDataProvider.OuvrirCase(ParticipantSelectionne.Id, caseVM.Id);

            if (estOuverte)
            {
                caseVM.EstOuverte = true;
                TotalPoints = _caseDataProvider.GetTotalPoints(ParticipantSelectionne.Id);
            }

            return estOuverte;
        }

        /// <summary>
        /// Retourne la date choisie dans le CalendarDatePicker, ou la date d'aujourd'hui si aucune date n'est choisie
        /// </summary>
        /// <returns>La date choisie, sans l'heure</returns>
        private DateTime GetDateChoisie()
        {
            if (DateDuJour == null)
            {
                return DateTime.Today;
            }

            return DateDuJour.Value.Date;
        }
    }
}
