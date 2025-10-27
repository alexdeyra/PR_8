using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using PR8.Models;

namespace PR8.Pages
{
    public partial class AppointmentPage : Page
    {
        private NewPatient currentPatient;
        private string patientsPath;

        public AppointmentPage(NewPatient patient)
        {
            InitializeComponent();
            currentPatient = patient;
            patientsPath = Path.Combine(AppContext.BaseDirectory, "files", "patients");

            LoadPatientInfo();
            LoadAppointmentHistory();
        }

        private void LoadPatientInfo()
        {
            PatientInfoText.Text = $"{currentPatient.LastName} {currentPatient.Name} {currentPatient.MiddleName}";
            PatientPhoneText.Text = $"Телефон: {currentPatient.PhoneNumber}";
        }

        private void LoadAppointmentHistory()
        {
            try
            {
                AppointmentsListView.Items.Clear();

                if (currentPatient.AppointmentStories != null)
                {
                    foreach (var appointment in currentPatient.AppointmentStories)
                    {
                        AppointmentsListView.Items.Add(appointment);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории приемов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveAppointment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string diagnosis = DiagnosisTextBox.Text.Trim();
                string recommendations = RecommendationsTextBox.Text.Trim();

                if (diagnosis == "Введите диагноз" || string.IsNullOrWhiteSpace(diagnosis) ||
                    recommendations == "Введите рекомендации" || string.IsNullOrWhiteSpace(recommendations))
                {
                    MessageBox.Show("Заполните диагноз и рекомендации", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Создаем новый прием
                var newAppointment = new Appointment
                {
                    Date = DateTime.Now,
                    DoctorId = 12345,
                    Diagnosis = CleanText(diagnosis),
                    Recommendations = CleanText(recommendations)
                };

                // Добавляем в историю пациента
                if (currentPatient.AppointmentStories == null)
                    currentPatient.AppointmentStories = new ObservableCollection<Appointment>();

                currentPatient.AppointmentStories.Add(newAppointment);

                // Сохраняем в файл
                SavePatientToFile();

                // Обновляем список на экране
                LoadAppointmentHistory();

                // Очищаем поля
                DiagnosisTextBox.Text = "Введите диагноз";
                DiagnosisTextBox.Foreground = System.Windows.Media.Brushes.Gray;
                RecommendationsTextBox.Text = "Введите рекомендации";
                RecommendationsTextBox.Foreground = System.Windows.Media.Brushes.Gray;

                MessageBox.Show("Прием успешно сохранен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении приема: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SavePatientToFile()
        {
            try
            {
                // Находим файл пациента по ФИО
                var patientFiles = Directory.GetFiles(patientsPath, "P_*.json");
                foreach (var file in patientFiles)
                {
                    string json = File.ReadAllText(file);
                    var patient = JsonSerializer.Deserialize<NewPatient>(json);

                    if (patient != null &&
                        patient.LastName == currentPatient.LastName &&
                        patient.Name == currentPatient.Name &&
                        patient.MiddleName == currentPatient.MiddleName)
                    {
                        // Обновляем историю приемов
                        patient.AppointmentStories = currentPatient.AppointmentStories;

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
                throw new Exception($"Ошибка сохранения пациента: {ex.Message}");
            }
        }

        private void EditPatient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditPatientPage(currentPatient));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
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

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox && textBox.Foreground.ToString() == "#FF808080")
            {
                textBox.Text = "";
                textBox.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox && string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Foreground = System.Windows.Media.Brushes.Gray;
                if (textBox == DiagnosisTextBox) textBox.Text = "Введите диагноз";
                else if (textBox == RecommendationsTextBox) textBox.Text = "Введите рекомендации";
            }
        }
    }
}