using System.Windows;

namespace User0001
{
    /// <summary>
    /// Реализация окна для перевозчика
    /// </summary>
    public partial class OknoPerevozchika : Window
    {
        public OknoPerevozchika()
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
