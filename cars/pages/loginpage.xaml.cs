using System.Windows;
using System.Windows.Controls;

namespace cars.pages
{
    public partial class loginpage : Page
    {
        public loginpage()
        {
            InitializeComponent();
        }

        private void SeConnecter_Click(object sender, RoutedEventArgs e)
        {
            string nom = NomTextBox.Text;
            string prenom = PrenomTextBox.Text;
            string tel = TelTextBox.Text;

            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom) || string.IsNullOrWhiteSpace(tel))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Utilisateur user = new Utilisateur(nom, prenom, tel);
            categoriespage catPage = new categoriespage(user);
            this.NavigationService.Navigate(catPage);
        }
    }
}
