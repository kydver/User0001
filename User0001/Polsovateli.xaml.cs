using System.Linq;
using System.Windows;

namespace User0001
{
    /// <summary>
    /// Окно управления пользователями, позволяет просматривать, добавлять, редактировать и удалять пользователей
    /// </summary>
    public partial class Polsovateli : Window
    {
        public Polsovateli()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            UserGrid.ItemsSource = user0001Entities.GetContext().Polsovatelu.ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            new Profil(null).Show();
            Hide();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var user = (sender as FrameworkElement)?.DataContext as Polsovatelu;
            if (user == null) return;

            new Profil(user).Show();
            Hide();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var user = (sender as FrameworkElement)?.DataContext as Polsovatelu;
            if (user == null) return;

            if (MessageBox.Show("Удалить пользователя?", "Подтверждение",
                MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            var db = user0001Entities.GetContext();
            db.Polsovatelu.Remove(user);
            db.SaveChanges();

            LoadData();
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            OknoMenegjera okno = new OknoMenegjera();
            Hide();
        }
    }
}