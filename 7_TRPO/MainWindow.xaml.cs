using System.Windows;
using System.IO;
using System.Text.Json;

namespace _7_TRPO
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Doctor CurrentDoctor = new Doctor();
        private Doctor newDoctor = new Doctor();
        private Pacient CurrentPacient = new Pacient();
        private Pacient newPacient = new Pacient();

        private void ResetUser(object sender, RoutedEventArgs e)
        {
            var currentDoctor = (Doctor)Resources["CurrentDoctor"];
        }

        private void NewDoctor(object sender, RoutedEventArgs e)
        {
            string currentID = "";
            int count = 0;
            if (newDoctor.Name == "" || newDoctor.LastName == "" || newDoctor.MiddleName == "" || newDoctor.Specialisation == "" || newDoctor.Password == ""||newDoctor.RepeatPassword =="")
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            if (Pass1.Text != Pass2.Text)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }
            if (!File.Exists("id.txt"))
            {
                currentID = "00001";
                File.WriteAllText("id.txt", currentID);
            }
            else
            {
                count = File.ReadAllLines("id.txt").Length;
                count++;
                newDoctor.Id = count;
                currentID = count.ToString().PadLeft(5, '0');
                File.AppendAllText("id.txt", "\n" + currentID);
            }
            string jsonString = JsonSerializer.Serialize(newDoctor);
            File.WriteAllText("D_" + currentID + ".json", jsonString);
            MessageBox.Show($"Успешно зарегистрирован, \n\nВАЖНО: Ваш ID для входа - {count}");
        }

        private void D_SignIn(object sender, RoutedEventArgs e)
        {
            D_SignId.Text = D_SignId.Text.PadLeft(5, '0');
            if (!File.Exists("D_" + $"{D_SignId.Text}" + ".json"))
            {
                MessageBox.Show("Такой идентификатор пользователя не найден");
                return;
            }
            else
            {
                string json = File.ReadAllText("D_" + $"{D_SignId.Text}" + ".json");
                Doctor? findedDoctor = JsonSerializer.Deserialize<Doctor>(json);
                if (findedDoctor?.Password == D_SignPass.Password)
                {
                    CurrentDoctor = findedDoctor;
                    MessageBox.Show("Вход успешен!");
                    D_current.DataContext = CurrentDoctor;
                }
            }
        }

        private void P_Search(object sender, RoutedEventArgs e)
        {
            P_search.Text = P_search.Text.PadLeft(7, '0');
            if (!File.Exists("P_" + $"{P_search.Text}" + ".json"))
            {
                MessageBox.Show("Такой пациент не найден");
                return;
            }
            else
            {
                string json = File.ReadAllText("P_" + $"{P_search.Text}" + ".json");
                Pacient? findedPacient = JsonSerializer.Deserialize<Pacient>(json);
                CurrentPacient = findedPacient;
                MessageBox.Show("Вход успешен!");
                P_current.DataContext = CurrentPacient;
                //НАдо поменять xaml BINDING у полей
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = CurrentDoctor;
            D_RegisterForm.DataContext = newDoctor;
            D_current.DataContext = CurrentDoctor;
            P_current.DataContext = CurrentPacient;
        }

        private void NewPacient(object sender, RoutedEventArgs e)
        {
            string currentID = "";
            int count = 0;
            if (newPacient.Name == "" || newPacient.LastName == "" || newPacient.MiddleName == "" || P_Birthday.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            if (!File.Exists("P_id.txt"))
            {
                currentID = "0000001";
                File.WriteAllText("P_id.txt", currentID);
            }
            else
            {
                count = File.ReadAllLines("P_id.txt").Length;
                count++;
                newPacient.Id = count;
                currentID = count.ToString().PadLeft(7, '0');
                File.AppendAllText("P_id.txt", "\n" + currentID);
            }
            string jsonString = JsonSerializer.Serialize(newPacient);
            File.WriteAllText("P_" + currentID + ".json", jsonString);
            MessageBox.Show($"Пациент успешно зарегистрирован!");
        }
    }
}