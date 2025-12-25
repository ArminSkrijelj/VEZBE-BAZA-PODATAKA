using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Z1;

namespace Z1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private Person person;
        public ObservableCollection<Person> Persons { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;
        public Person Person
        {
            get { return person; }
            set
            {
                person = value;
                OnPropertyChanged();
            }
        }
        public DB baza { set; get; }
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public MainWindow()
        {
            Person = new Person();
            Persons = new ObservableCollection<Person>();
            baza = new DB();
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            baza.snimanjePodataka(Person);
            Person p = new Person
            {
                FirstName = Person.FirstName,
                LastName = Person.LastName,
                PhoneNumber = Person.PhoneNumber,
                Email = Person.Email
            };
            Persons.Add(p);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var podaci = baza.citanjePodataka();
            //List<object> podaci = new List<object>();
            //podaci.Add(new Person { FirstName = "Test" });
            //podaci.Add("NISAM PERSON");   // ❌ pogrešan tip
            //podaci.Add(123);              // ❌ pogrešan tip

            foreach (var item in podaci)
            {
                var person = item as Person;
                if(person != null)
                    Persons.Add(person);
            }
        }
    }
}