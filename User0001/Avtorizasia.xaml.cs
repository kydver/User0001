using System;
using System.Linq;
using System.Windows;

namespace User0001
{
    /// <summary>
    /// Авторизация и вход в систему
    /// </summary>
    public partial class Avtorizasia : Window
    {
        public Avtorizasia()
        {
            InitializeComponent();
        }

        private void Button_Login(object sender, RoutedEventArgs e)
        {
            try
            {
                int id = int.Parse(IdTextBox.Text);

                var user = user0001Entities.GetContext().Polsovatelu
                    .FirstOrDefault(x => x.IdPolsovatela == id && x.Parol == ParolTextBox.Text);

                if (user != null)
                {
                    Manager.CurrentUser = user;

                    if (user.IdRoli == 1)
                    {
                        new OknoMenegjera().Show();
                      
                    }
                    else if (user.IdRoli == 2)
                    {
                        new OknoProizvoditela().Show();
                    }
                    else if (user.IdRoli == 3)
                    {
                        new OknoPotrebitela().Show();
                    }
                    else if (user.IdRoli == 4)
                    {
                        new OknoDirectora().Show();
                    }
                 
                    else
                    {
                        MessageBox.Show("Неизвестная роль");
                        return;
                    }

                    Hide();
                }
                else
                {
                    MessageBox.Show("Пользователь не найден");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ZakrutButton(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
