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
        // Общие свойства для всех сотрудников
        public string Name { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }

        // Абстрактное свойство для определения типа
        public abstract string EmployeeType { get; }

        // Абстрактный метод для обновления данных
        public abstract void UpdateEmployee(string name, int age, decimal salary);

        // Переопределяем ToString для вывода в ListBox
        public override string ToString()
        {
            return $"{EmployeeType}: {Name}, {Age} лет, ЗП: {Salary} руб.";
        }
    }

    // Шаг 2. Описываем производные классы
    public class Developer : Employee
    {
        public override string EmployeeType
        {
            get { return "Разработчик"; }
        }

        public override void UpdateEmployee(string name, int age, decimal salary)
        {
            Name = name;
            Age = age;
            Salary = salary;
        }
    }

    public class Tester : Employee
    {
        public override string EmployeeType
        {
            get { return "Тестировщик"; }
        }

        public override void UpdateEmployee(string name, int age, decimal salary)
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

        public override void UpdateEmployee(string name, int age, decimal salary)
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
                string type = (cbEmployeeType.SelectedItem as ComboBoxItem).Content.ToString();
                switch (type)
                {
                    case "Разработчик":
                        employee = new Developer();
                        break;
                    case "Тестировщик":
                        employee = new Tester();
                        break;
                    case "Менеджер":
                        employee = new Manager();
                        break;
                }

                // Заполняем и отображаем сотрудника
                if (employee != null)
                {
                    employee.UpdateEmployee(
                        NameTextBox.Text,
                        int.Parse(AgeTextBox.Text),
                        decimal.Parse(SalaryTextBox.Text)
                    );

                    employees.Add(employee);
                    UpdateEmployeesList(); // Обновляем ListBox
                    ClearFields();         // Очищаем поля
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
                    selectedEmployee.UpdateEmployee(
                        NameTextBox.Text,
                        int.Parse(AgeTextBox.Text),
                        decimal.Parse(SalaryTextBox.Text)
                    );

                    UpdateEmployeesList();
                    ClearFields();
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
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedEmployee != null)
            {
                employees.Remove(selectedEmployee);
                selectedEmployee = null;
                UpdateEmployeesList();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для удаления");
            }
        }

        // Шаг 8. Отображаем выделенную информацию
        private void lbEmployees_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbEmployees.SelectedIndex != -1)
            {
                selectedEmployee = employees[lbEmployees.SelectedIndex];
                NameTextBox.Text = selectedEmployee.Name;
                AgeTextBox.Text = selectedEmployee.Age.ToString();
                SalaryTextBox.Text = selectedEmployee.Salary.ToString();

                // Устанавливаем тип в ComboBox
                foreach (ComboBoxItem item in cbEmployeeType.Items)
                {
                    if (item.Content.ToString() == selectedEmployee.EmployeeType)
                    {
                        cbEmployeeType.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        // Шаг 9. Вспомогательный метод обновления ListBox
        private void UpdateEmployeesList()
        {
            lbEmployees.ItemsSource = null;
            lbEmployees.ItemsSource = employees;
        }

        // Шаг 10. Вспомогательный метод очистки полей
        private void ClearFields()
        {
            NameTextBox.Text = "";
            AgeTextBox.Text = "";
            SalaryTextBox.Text = "";
            cbEmployeeType.SelectedIndex = 0;
        }
    }
}