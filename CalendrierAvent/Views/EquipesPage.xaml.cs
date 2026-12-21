using CalendrierAvent.Data;
using CalendrierAvent.Data.Data;
using CalendrierAvent.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CalendrierAvent.Views
{
    public sealed partial class EquipesPage : Page
    {
        private readonly CalendrierAventDbContext _context;

        public EquipesViewModel ViewModel { get; }

        /// <summary>
        /// Crée la page, son contexte de base de données et son ViewModel
        /// </summary>
        public EquipesPage()
        {
            _context = new CalendrierAventDbContext();
            ViewModel = new EquipesViewModel(new EquipeDataProvider(_context), new ParticipantDataProvider(_context), new CaseDataProvider(_context));

            InitializeComponent();
        }

        /// <summary>
        /// Charge les données à chaque arrivée sur la page
        /// </summary>
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            ViewModel.ChargerDonnees();
        }

        /// <summary>
        /// Libère le contexte de base de données en quittant la page
        /// </summary>
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }

        /// <summary>
        /// Ajoute le participant sélectionné (sans équipe) à l'équipe sélectionnée
        /// </summary>
        private void btnAssigner_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.AssignerParticipant();
        }

        /// <summary>
        /// Retire le membre sélectionné de son équipe
        /// </summary>
        private void btnRetirer_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.RetirerParticipant();
        }

        /// <summary>
        /// Supprime l'équipe sélectionnée après une confirmation.
        /// Ses membres restent dans la base de données, sans équipe.
        /// </summary>
        private async void btnSupprimerEquipe_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.EquipeSelectionnee is null)
            {
                return;
            }

            string nomEquipe = ViewModel.EquipeSelectionnee.Nom;
        }
    }
}
