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
    public sealed partial class FormulaireCasePage : Page
    {
        private readonly CalendrierAventDbContext _context;

        public FormulaireCaseViewModel ViewModel { get; }

        /// <summary>
        /// Crée la page, son contexte de base de données et son ViewModel
        /// </summary>
        public FormulaireCasePage()
        {
            _context = new CalendrierAventDbContext();
            ViewModel = new FormulaireCaseViewModel(new CaseDataProvider(_context));

            InitializeComponent();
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
        /// Enregistre la case et revient à la liste des cases.
        /// Affiche un message si la case n'a pas été ajoutée (champs invalides ou jour déjà utilisé).
        /// </summary>
        private async void btnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.Enregistrer())
            {
                Frame.GoBack();
                return;
            }

            ContentDialog message = new ContentDialog
            {
                Title = "Case non ajoutée",
                Content = "La case n'a pas été ajoutée. Vérifiez les champs ou choisissez un jour qui n'a pas encore de case.",
                CloseButtonText = "Fermer",
                XamlRoot = this.XamlRoot
            };

            await message.ShowAsync();
        }

        /// <summary>
        /// Revient à la liste des cases sans enregistrer
        /// </summary>
        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack();
        }
    }
}
