using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Collections.Generic;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RPM10_AbstractClass
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public abstract class Sotrudnik
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double Zarplata { get; set; }
        public abstract string TipSotrudnika { get; }

        public abstract void UpdateSpisok(string name, int age, double zarplata);

        public override string ToString()
        {
            return $"{TipSotrudnika}: {Name}, {Age} лет, ЗП: {Zarplata} руб.";
        }
    }

    public class Razrab : Sotrudnik
    {
        public override string TipSotrudnika { get { return "Разработчик"; } }
        public override void UpdateSpisok(string name, int age, double zarplata)
        {
            Name = name; Age = age; Zarplata = zarplata;
        }
    }

    public class Toster : Sotrudnik
    {
        public override string TipSotrudnika { get { return "Тестировщик"; } }
        public override void UpdateSpisok(string name, int age, double zarplata)
        {
            Name = name; Age = age; Zarplata = zarplata;
        }
    }

    public class Manager : Sotrudnik
    {
        public override string TipSotrudnika { get { return "Менеджер"; } }
        public override void UpdateSpisok(string name, int age, double zarplata)
        {
            Name = name; Age = age; Zarplata = zarplata;
        }
    }

    public partial class MainWindow : Window
    {
        private List<Sotrudnik> spisokSotrudnikov = new List<Sotrudnik>();
        private Sotrudnik vybranSotrudnik = null;

        public MainWindow()
        {
            InitializeComponent();
        }

        private bool Proverka(out int age, out double zarplata)
        {
            age = 0;
            zarplata = 0;

            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка");
                return false;
            }

            if (!int.TryParse(tbAge.Text, out age))
            {
                MessageBox.Show("Введите полное кол-во лет", "Ошибка");
                return false;
            }
            if (age <= 0 || age > 150)
            {
                MessageBox.Show("Возраст должен быть в пределах разумного", "Ошибка");
                return false;
            }

            if (!double.TryParse(tbZP.Text, out zarplata))
            {
                MessageBox.Show("Зарплата желательно целая (копейки не в моде)", "Ошибка");
                return false;
            }
            if (zarplata < 0 || zarplata > 1500000) 
            {
                MessageBox.Show("Зарплата должна быть в пределах разумного", "Ошибка");
                return false;
            }

            return true; 
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Proverka(out int vozrast, out double zarplata)) return;

            Sotrudnik sotrudnik = null;
            string tip = cbSpisok.Text;
            switch (tip)
            {
                case "Разработчик": sotrudnik = new Razrab(); 
                    break;
                case "Тестировщик": sotrudnik = new Toster();
                    break;
                case "Менеджер": sotrudnik = new Manager();
                    break;
            }      
             sotrudnik.UpdateSpisok(tbName.Text, vozrast, zarplata);
             spisokSotrudnikov.Add(sotrudnik);
             ObnovitList();
             Clear();
        }


        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (vybranSotrudnik == null)
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка");
                return;
            }

            if (!Proverka(out int vozrast, out double zarplata)) return;

            vybranSotrudnik.UpdateSpisok(tbName.Text, vozrast, zarplata);
            ObnovitList();
            Clear();
        }
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (vybranSotrudnik != null)
            {
                spisokSotrudnikov.Remove(vybranSotrudnik);
                vybranSotrudnik = null;
                ObnovitList();
                Clear();
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для удаления", "Ошибка");
            }
        }

        private void lbSotrudniki_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbSotrudniki.SelectedIndex != -1)
            {
                vybranSotrudnik = spisokSotrudnikov[lbSotrudniki.SelectedIndex];
                tbName.Text = vybranSotrudnik.Name;
                tbAge.Text = vybranSotrudnik.Age.ToString();
                tbZP.Text = vybranSotrudnik.Zarplata.ToString();

                foreach (ComboBoxItem item in cbSpisok.Items)
                {
                    if (item.Content.ToString() == vybranSotrudnik.TipSotrudnika)
                    {
                        cbSpisok.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void ObnovitList()
        {
            lbSotrudniki.ItemsSource = null;
            lbSotrudniki.ItemsSource = spisokSotrudnikov;
        }

        private void Clear()
        {
            tbName.Text = "";
            tbAge.Text = "";
            tbZP.Text = "";
            cbSpisok.SelectedIndex = 0;
            vybranSotrudnik = null;
        }
    }
}