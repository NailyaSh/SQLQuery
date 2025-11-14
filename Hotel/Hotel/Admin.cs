using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Hotel
{
    public partial class Admin : Form
    {
        private string sqlConnectionString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
        public Admin()
        {
            InitializeComponent();
            this.Show();
            textBoxFioAdmin.Validating += textBoxFioAdmin_Validating;
        }

        private void textBoxFioAdmin_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(textBoxFioAdmin.Text))
            {
                errorProviderAdmin.SetError(textBoxFioAdmin, "Не указано ФИО!");
            }
            else if (int.TryParse(textBoxFioAdmin.Text, out int number))
            {
                errorProviderAdmin.SetError(textBoxFioAdmin, "ФИО не может состоять из цифр!");
            }
            else if (textBoxFioAdmin.Text.Length < 10)
            {
                errorProviderAdmin.SetError(textBoxFioAdmin, "Слишком короткое ФИО!");
            }
            else
            {
                errorProviderAdmin.Clear();
            }
        }

        private void buttonAddAdmin_Click(object sender, EventArgs e)
        {
            var NewValueOfFio = textBoxFioAdmin.Text;
            var CountFioAdmin = 0;
            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT COUNT(*) as CountFioAdmin FROM ADMIN
                                            WHERE FIO_ADMIN = @newValueOfFio";

                    command.Parameters.Add("@newValueOfFio", SqlDbType.NVarChar).Value = NewValueOfFio;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CountFioAdmin = (int)reader[0];
                        }
                    }
                    connection.Close();
                }
            }

            if (CountFioAdmin != 0)
            {
                MessageBox.Show("Сотрудник есть в базе!");
                return;
            }

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"INSERT INTO ADMIN
                                            VALUES (@FIO, @IdJournal)";

                    command.Parameters.Add("@FIO", SqlDbType.NVarChar).Value = (textBoxFioAdmin.Text);
                    command.Parameters.Add("@IdJournal", SqlDbType.Int).Value = Convert.ToInt32(comboIdRegJournal.Text);

                    command.ExecuteNonQuery();

                    connection.Close();
                }
            }

            MessageBox.Show("Новый сотрудник добавлен!");
            this.Close();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT ID_JOURNAL FROM REG_JOURNAL";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            comboIdRegJournal.Items.Add(reader[0].ToString());
                        }
                    }
                    connection.Close();
                }
            }
        }

        private static Admin instance;
        public static Admin GetInstance()
        {
            if (instance == null || instance.IsDisposed)
            {
                instance = new Admin();
            }
            else
            {
                if (instance.WindowState == FormWindowState.Minimized)
                {
                    instance.WindowState = FormWindowState.Normal;
                }

                instance.BringToFront();
            }

            return instance;
        }
    }
}
