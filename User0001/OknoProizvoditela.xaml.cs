using System.Windows;

namespace User0001
{
    /// <summary>
    /// Реализация окна для производителя
    /// </summary>
    public partial class OknoProizvoditela : Window
    {
        public OknoProizvoditela()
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
