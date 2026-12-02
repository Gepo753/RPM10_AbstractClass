using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RPM10_AbstractClass
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public abstract class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public abstract string EmployeeType { get; }

        public abstract void UpdateSpisok(string name, int age, decimal salary);

        public override string ToString()
        {
            return $"{EmployeeType}: {Name}, {Age} лет, ЗП: {Salary} руб.";
        }
    }

    // Шаг 2. Описываем производные классы
    public class Razrab : Employee
    {
        public override string EmployeeType
        {
            get { return "Разработчик"; }
        }

        public override void UpdateSpisok(string name, int age, decimal salary)
        {
            Name = name;
            Age = age;
            Salary = salary;
        }
    }

    public class Toster : Employee
    {
        public override string EmployeeType
        {
            get { return "Тестировщик"; }
        }

        public override void UpdateSpisok(string name, int age, decimal salary)
        {
            Name = name;
            Age = age;
            Salary = salary;
        }
    }

    public class Manager : Employee
    {
        public override string EmployeeType
        {
            get { return "Менеджер"; }
        }

        public override void UpdateSpisok(string name, int age, decimal salary)
        {
            Name = name;
            Age = age;
            Salary = salary;
        }
    }

    public partial class MainWindow : Window
    {
        // Шаг 4. Описываем глобальные объекты (коллекция и выбранный элемент)
        private List<Employee> employees = new List<Employee>();
        private Employee selectedEmployee = null;

        public MainWindow()
        {
            InitializeComponent();
        }

        // Шаг 5. Добавление элемента в коллекцию
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Создаем ссылку на базовый класс
                Employee employee = null;

                // Создаем выбранного сотрудника
                string type = (cbSpisok.SelectedItem as ComboBoxItem).Content.ToString();
                switch (type)
                {
                    case "Разработчик":
                        employee = new Razrab();
                        break;
                    case "Тестировщик":
                        employee = new Toster();
                        break;
                    case "Менеджер":
                        employee = new Manager();
                        break;
                }

                // Заполняем и отображаем сотрудника
                if (employee != null)
                {
                    employee.UpdateSpisok(
                        tbName.Text,
                        int.Parse(tbAge.Text),
                        decimal.Parse(tbZP.Text)
                    );

                    employees.Add(employee);
                    UpdateEmployeesList(); 
                    Clear();         
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка ввода: {ex.Message}");
            }
        }

        // Шаг 6. Обновление элемента в коллекции
        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedEmployee != null)
            {
                try
                {
                    selectedEmployee.UpdateSpisok(
                        tbName.Text,
                        int.Parse(tbAge.Text),
                        decimal.Parse(tbZP.Text)
                    );

                    UpdateEmployeesList();
                    Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для изменения");
            }
        }

        // Шаг 7. Удаление элемента из коллекции
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedEmployee != null)
            {
                employees.Remove(selectedEmployee);
                selectedEmployee = null;
                UpdateEmployeesList();
                Clear();
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для удаления");
            }
        }

        // Шаг 8. Отображаем выделенную информацию
        private void lbSotrudniki_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbSotrudniki.SelectedIndex != -1)
            {
                selectedEmployee = employees[lbSotrudniki.SelectedIndex];
                tbName.Text = selectedEmployee.Name;
                tbAge.Text = selectedEmployee.Age.ToString();
                tbZP.Text = selectedEmployee.Salary.ToString();

                // Устанавливаем тип в ComboBox
                foreach (ComboBoxItem item in cbSpisok.Items)
                {
                    if (item.Content.ToString() == selectedEmployee.EmployeeType)
                    {
                        cbSpisok.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        // Шаг 9. Вспомогательный метод обновления ListBox
        private void UpdateEmployeesList()
        {
            lbSotrudniki.ItemsSource = null;
                lbSotrudniki.ItemsSource = employees;
        }

        // Шаг 10. Вспомогательный метод очистки полей
        private void Clear()
        {
            tbName.Text = "";
            tbAge.Text = "";
            tbZP.Text = "";
            cbSpisok.SelectedIndex = 0;
        }
    }
}