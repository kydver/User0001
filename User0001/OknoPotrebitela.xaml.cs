using System.Windows;

namespace User0001
{
    /// <summary>
    /// Реализация окна для Потребителя
    /// </summary>
    public partial class OknoPotrebitela : Window
    {
        public OknoPotrebitela()
        {
            InitializeComponent();
        }

        private void NazadButton(object sender, RoutedEventArgs e)
        {
            new Avtorizasia().Show();
            Close();
        }
    }
}
