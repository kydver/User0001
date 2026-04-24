using System.Windows;

namespace User0001
{
    /// <summary>
    /// Окно для работы менеджера
    /// </summary>
  
        public partial class OknoMenegjera : Window
        {
            public OknoMenegjera()
            {
                InitializeComponent();
            }

            private void NazadButton(object sender, RoutedEventArgs e)
            {
                new Avtorizasia().Show();
            Hide();
            }

            private void ProfilButton(object sender, RoutedEventArgs e)
            {
                new Profil(Manager.CurrentUser).Show();
                Hide();
        }

            private void PolsovateliButton(object sender, RoutedEventArgs e)
            {
                new Polsovateli().Show();
            Hide();
            }
        }
    
}