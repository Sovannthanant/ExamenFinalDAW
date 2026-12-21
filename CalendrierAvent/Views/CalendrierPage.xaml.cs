using CalendrierAvent.Data;
using CalendrierAvent.Data.Data;
using CalendrierAvent.ViewModels;
using CalendrierAvent.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Threading.Tasks;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CalendrierAvent.Views
{
    public sealed partial class CalendrierPage : Page
    {
        private readonly CalendrierAventDbContext _context;

        public MainCalendrierViewModel ViewModel { get; }

        /// <summary>
        /// Crée la page, son contexte de base de données et son ViewModel
        /// </summary>
        public CalendrierPage()
        {
            _context = new CalendrierAventDbContext();
            ViewModel = new MainCalendrierViewModel(new CaseDataProvider(_context), new ParticipantDataProvider(_context));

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
        /// Ouvre la case de la carte cliquée pour le participant sélectionné.
        /// Affiche son contenu, ou un message si l'ouverture est refusée.
        /// </summary>
        private async void btnOuvrir_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.ParticipantSelectionne is null)
            {
                await AfficherMessageAsync("Aucun participant", "Choisissez d'abord un participant.");
                return;
            }

            // Le bouton est dans la carte : son DataContext est la case de cette carte
            if (sender is Button bouton && bouton.DataContext is CaseCalendrierViewModel caseVM)
            {
                if (ViewModel.OuvrirCase(caseVM))
                {
                    await AfficherContenuAsync(caseVM);
                }
                else
                {
                    await AfficherMessageAsync("Case non disponible", "Cette case est verrouillée ou déjà ouverte.");
                }
            }
        }

        /// <summary>
        /// Affiche le contenu d'une case qui vient d'être ouverte
        /// </summary>
        /// <param name="caseVM">La case ouverte</param>
        private async Task AfficherContenuAsync(CaseCalendrierViewModel caseVM)
        {
            ContentDialog dialogue = new ContentDialog
            {
                Title = $"Jour {caseVM.Jour} · {caseVM.Type}",
                Content = $"{caseVM.Titre}\n\n{caseVM.Description}\n\n+{caseVM.Points} points",
                CloseButtonText = "Fermer",
                XamlRoot = this.XamlRoot
            };

            await dialogue.ShowAsync();
        }

        /// <summary>
        /// Affiche un message à l'utilisateur
        /// </summary>
        /// <param name="titre">Le titre du dialogue</param>
        /// <param name="message">Le message affiché</param>
        private async Task AfficherMessageAsync(string titre, string message)
        {
            ContentDialog dialogue = new ContentDialog
            {
                Title = titre,
                Content = message,
                CloseButtonText = "Fermer",
                XamlRoot = this.XamlRoot
            };

            await dialogue.ShowAsync();
        }
    }
}
