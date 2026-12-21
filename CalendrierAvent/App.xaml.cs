using CalendrierAvent.Data;
using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CalendrierAvent
{
    /// <summary>
    /// Application : ajoute les données initiales, puis ouvre la fenêtre principale
    /// </summary>
    public partial class App : Application
    {
        private Window? _window;

        /// <summary>
        /// Crée l'application (premier code exécuté)
        /// </summary>
        public App()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Appelée au lancement de l'application : ajoute les données initiales, puis ouvre la fenêtre principale
        /// </summary>
        /// <param name="args">Les informations sur le lancement</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            InitialiserDonnees();
            _window = new MainWindow();
            _window.Activate();
        }

        /// <summary>
        /// Ajoute les données initiales dans la base de données (DataSeeder)
        /// </summary>
        private void InitialiserDonnees()
        {
            // La base de données doit d'abord être créée dans la console du Gestionnaire de package :
            //      Add-Migration <NomMigration> -StartupProject CalendrierAvent.Data
            //      Update-Database -StartupProject CalendrierAvent.Data
            // L'application n'applique pas les migrations : elle ajoute seulement les données initiales.
            using CalendrierAventDbContext context = new CalendrierAventDbContext();

            DataSeeder seeder = new DataSeeder(context);
            seeder.Seed();
        }
    }
}
