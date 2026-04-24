using System;
using System.Linq;
using System.Windows;

namespace User0001
{
    /// <summary>
    /// Окно профиля пользователя, позволяет просматривать и редактировать информацию о пользователе
    /// </summary>
    public partial class Profil : Window
    {
        private Polsovatelu _user;
        private bool _isNew;

        public Profil(Polsovatelu user)
        {
            InitializeComponent();

            _isNew = user == null;
            _user = user ?? new Polsovatelu();

            LoadData();
        }

        private void LoadData()
        {
            if (_isNew) return;

            FioTextBox.Text = _user.FIO ?? "";
            PochtaTextBox.Text = _user.Pochta ?? "";
            PhoneTextBox.Text = _user.Telefon.ToString();
            PasswordTextBox.Text = _user.Parol ?? "";
            PolTextBox.Text = _user.Pol ?? "";
            AdresTextBox.Text = _user.Adres ?? "";
            DateTextBox.Text = _user.DataRojdenia.ToString();
            StajTextBox.Text = _user.StajRabotuLet.ToString();
        }

        private void Button_Save(object sender, RoutedEventArgs e)
        {
            try
            {
                var db = user0001Entities.GetContext();

                _user.FIO = FioTextBox.Text;
                _user.Pochta = PochtaTextBox.Text;
                _user.Parol = PasswordTextBox.Text;
                _user.Pol = PolTextBox.Text;
                _user.Adres = AdresTextBox.Text;

                _user.Telefon = long.TryParse(PhoneTextBox.Text, out var tel) ? tel : 0;

                if (DateTime.TryParse(DateTextBox.Text, out var dt))
                    _user.DataRojdenia = dt;

                _user.StajRabotuLet = int.TryParse(StajTextBox.Text, out var staj) ? staj : 0;

                if (_isNew)
                {
                    _user.IdPolsovatela =
                        db.Polsovatelu.Any()
                        ? db.Polsovatelu.Max(x => x.IdPolsovatela) + 1
                        : 1;

                    db.Polsovatelu.Add(_user);
                }

                db.SaveChanges();

                MessageBox.Show("Сохранено");

                new Polsovateli().Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Button_Back(object sender, RoutedEventArgs e)
        {
            new OknoMenegjera().Show();
            Close();
        }
    }
}