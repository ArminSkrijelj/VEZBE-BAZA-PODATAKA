using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Z1;

namespace Z1
{
    public class DB
    {
        //public SqlConnection connection; ako hocete da vezete za sql server bazu
        //public OleDbConnection connection = new OleDbConnection();
        //public OleDbCommand command;

        public SqlConnection connection = new SqlConnection();
        public SqlCommand command;
        public DB()
        {
            connection.ConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Baza;Integrated Security=True;TrustServerCertificate=True;";
            command = connection.CreateCommand();
        }
        // CRUD
        public void snimanjePodataka(Person person)
        {
            try
            {
                connection.Open();
                command.CommandText = $"INSERT INTO Person VALUES ('{person.FirstName}','{person.LastName}','{person.PhoneNumber}','{person.Email}')";
                command.ExecuteNonQuery();
                connection.Close();
                MessageBox.Show("Uspesno dodavanje podataka u bazu");
            }
            catch (SqlException ex)
            {
                if (connection != null)
                    connection.Close();
                MessageBox.Show(ex.Message);
            }
        }
        //read
        public List<Person> citanjePodataka()
        {
            var persons = new List<Person>();
            try
            {
                connection.Open();
                command.CommandText = "SELECT * FROM Person";
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    var person = new Person();
                    person.FirstName = reader["FirstName"].ToString();
                    person.LastName = reader["LastName"].ToString();
                    person.PhoneNumber = reader["PhoneNumber"].ToString();
                    person.Email = reader["Email"].ToString();
                    persons.Add(person);
                }
                connection.Close();
            }
            catch (SqlException ex)
            {
                if (connection != null)
                    connection.Close();
                MessageBox.Show(ex.Message);
            }
            return persons;
        }
        //update
        //delete
    }
}