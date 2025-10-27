using PR8.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PR8.Models
{
    public class NewPatient : INotifyPropertyChanged
    {
        private string id_;
        public string Id
        {
            get => id_;
            set
            {
                if (id_ != value)
                {
                    id_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private string name_ = "Введите имя";
        public string Name
        {
            get => name_;
            set
            {
                if (name_ != value)
                {
                    name_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private string lastname_ = "Введите фамилию";
        public string LastName
        {
            get => lastname_;
            set
            {
                if (lastname_ != value)
                {
                    lastname_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private string middlename_ = "Введите отчество";
        public string MiddleName
        {
            get => middlename_;
            set
            {
                if (middlename_ != value)
                {
                    middlename_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private DateTime birthday_ = DateTime.Now;
        public DateTime Birthday
        {
            get => birthday_;
            set
            {
                if (birthday_ != value)
                {
                    birthday_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private string phoneNumber_ = "Введите телефон";
        public string PhoneNumber
        {
            get => phoneNumber_;
            set
            {
                if (phoneNumber_ != value)
                {
                    phoneNumber_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private ObservableCollection<Appointment> appointmentStories_ = new ObservableCollection<Appointment>();
        public ObservableCollection<Appointment> AppointmentStories
        {
            get => appointmentStories_;
            set
            {
                if (appointmentStories_ != value)
                {
                    appointmentStories_ = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}