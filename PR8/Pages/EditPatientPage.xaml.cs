using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using PR8.Models;

namespace PR8.Pages
{
    public partial class EditPatientPage : Page
    {
        private NewPatient currentPatient;
        private NewPatient originalPatient;
        private string patientsPath;

        public EditPatientPage(NewPatient patient)
        {
            InitializeComponent();
            currentPatient = patient;
            patientsPath = Path.Combine(AppContext.BaseDirectory, "files", "patients");

            // Сохраняем оригинальные данные
            originalPatient = new NewPatient
            {
                LastName = patient.LastName,
                Name = patient.Name,
                MiddleName = patient.MiddleName,
                PhoneNumber = patient.PhoneNumber,
                AppointmentStories = patient.AppointmentStories
            };

            LoadPatientData();
        }

        private void LoadPatientData()
        {
            LastNameTextBox.Text = currentPatient.LastName;
            NameTextBox.Text = currentPatient.Name;
            MiddleNameTextBox.Text = currentPatient.MiddleName;
            PhoneTextBox.Text = currentPatient.PhoneNumber;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string lastName = LastNameTextBox.Text.Trim();
                string name = NameTextBox.Text.Trim();
                string middleName = MiddleNameTextBox.Text.Trim();
                string phone = PhoneTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(middleName) || string.IsNullOrWhiteSpace(phone))
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Обновляем данные
                currentPatient.LastName = CleanText(lastName);
                currentPatient.Name = CleanText(name);
                currentPatient.MiddleName = CleanText(middleName);
                currentPatient.PhoneNumber = CleanText(phone);

                // Сохраняем в файл
                SavePatientToFile();

                MessageBox.Show("Информация о пациенте успешно обновлена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SavePatientToFile()
        {
            try
            {
                // Находим файл пациента по оригинальным данным
                var patientFiles = Directory.GetFiles(patientsPath, "P_*.json");
                foreach (var file in patientFiles)
                {
                    string json = File.ReadAllText(file);
                    var patient = JsonSerializer.Deserialize<NewPatient>(json);

                    if (patient != null &&
                        patient.LastName == originalPatient.LastName &&
                        patient.Name == originalPatient.Name &&
                        patient.MiddleName == originalPatient.MiddleName)
                    {
                        // Обновляем данные
                        patient.LastName = currentPatient.LastName;
                        patient.Name = currentPatient.Name;
                        patient.MiddleName = currentPatient.MiddleName;
                        patient.PhoneNumber = currentPatient.PhoneNumber;

                        // Сохраняем обратно
                        string updatedJson = JsonSerializer.Serialize(patient, new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });

                        File.WriteAllText(file, updatedJson);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Восстанавливаем оригинальные данные
            currentPatient.LastName = originalPatient.LastName;
            currentPatient.Name = originalPatient.Name;
            currentPatient.MiddleName = originalPatient.MiddleName;
            currentPatient.PhoneNumber = originalPatient.PhoneNumber;

            NavigationService.GoBack();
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
    }
}