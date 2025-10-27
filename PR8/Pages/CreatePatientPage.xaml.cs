using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace PR8.Pages
{
    public partial class CreatePatientPage : Page
    {
        private string patientsPath;

        public CreatePatientPage()
        {
            InitializeComponent();

            patientsPath = System.IO.Path.Combine(AppContext.BaseDirectory, "files", "patients");
            System.IO.Directory.CreateDirectory(patientsPath);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string lastName = LastNameTextBox.Text.Trim();
                string name = NameTextBox.Text.Trim();
                string middleName = MiddleNameTextBox.Text.Trim();
                string phone = PhoneTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(lastName) || lastName == "Введите фамилию" ||
                    string.IsNullOrWhiteSpace(name) || name == "Введите имя" ||
                    string.IsNullOrWhiteSpace(middleName) || middleName == "Введите отчество" ||
                    string.IsNullOrWhiteSpace(phone) || phone == "Введите телефон")
                {
                    MessageBox.Show("Пожалуйста, заполните все поля!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                lastName = CleanText(lastName);
                name = CleanText(name);
                middleName = CleanText(middleName);
                phone = CleanText(phone);

                string patientId = GeneratePatientId();

                var patientData = new
                {
                    Id = patientId,
                    LastName = lastName,
                    Name = name,
                    MiddleName = middleName,
                    PhoneNumber = phone,
                    AppointmentStories = new object[0]
                };

                string filename = $"P_{patientId}.json";
                string fullPath = System.IO.Path.Combine(patientsPath, filename);

                string json = JsonSerializer.Serialize(patientData, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                System.IO.File.WriteAllText(fullPath, json);

                MessageBox.Show($"Пациент успешно создан!\nID пациента: {patientId}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании пациента: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private string GeneratePatientId()
        {
            System.Random random = new System.Random();
            string id;

            do
            {
                id = random.Next(1000000, 9999999).ToString();
            }
            while (System.IO.File.Exists(System.IO.Path.Combine(patientsPath, $"P_{id}.json")));

            return id;
        }

        private string CleanText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            char[] dangerousChars = { '<', '>', '|', '\"', ':', '?', '*', '/', '\\' };
            foreach (char c in dangerousChars)
            {
                text = text.Replace(c.ToString(), "");
            }

            return text.Trim();
        }

        private void TextBox_GotFocus(object sender, System.Windows.RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                if (textBox.Foreground.ToString() == "#FF808080")
                {
                    textBox.Text = "";
                    textBox.Foreground = System.Windows.Media.Brushes.Black;
                }
            }
        }

        private void TextBox_LostFocus(object sender, System.Windows.RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Foreground = System.Windows.Media.Brushes.Gray;

                    if (textBox == LastNameTextBox)
                        textBox.Text = "Введите фамилию";
                    else if (textBox == NameTextBox)
                        textBox.Text = "Введите имя";
                    else if (textBox == MiddleNameTextBox)
                        textBox.Text = "Введите отчество";
                    else if (textBox == PhoneTextBox)
                        textBox.Text = "Введите телефон";
                }
            }
        }
    }
}