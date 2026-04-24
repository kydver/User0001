using System.Windows;

namespace User0001
{
    /// <summary>
    /// Реализация окна для менеджера
    /// </summary>
    public partial class OknoDirectora : Window
    {
        public OknoDirectora()
        {
            InitializeComponent();
        }

        private void NazadButton(object sender, RoutedEventArgs e)
        {
            new Avtorizasia().Show();
            Close();
        }
        private void ProfilButton(object sender, RoutedEventArgs e)
        {
            new Profil(Manager.CurrentUser).Show();
            Hide();
        }
    }
}
