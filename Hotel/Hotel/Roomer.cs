using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class Roomer : Form
    {
        private string sqlConnectionString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
        private static Roomer instance;
        public Roomer()
        {
            InitializeComponent();
            this.Show();
            textBoxNameRoomer.Validating += textBoxNameRoomer_Validating;
            textBoxSurnameRoomer.Validating += textBoxSurnameRoomer_Validating;
            textBoxPatronymicRoomer.Validating += textBoxPatronymicRoomer_Validating;
            textBoxPassportRoomer.Validating += textBoxPassportRoomer_Validating;
            textBoxPhoneRoomer.Validating += textBoxPhoneRoomer_Validating;
        }

        public static Roomer GetInstance()
        {
            if (instance == null || instance.IsDisposed)
            {
                instance = new Roomer();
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

        private void textBoxNameRoomer_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(textBoxNameRoomer.Text))
            {
                errorProviderRoomer.SetError(textBoxNameRoomer, "Не указано имя!");
            }
            else if (int.TryParse(textBoxNameRoomer.Text, out int number))
            {
                errorProviderRoomer.SetError(textBoxNameRoomer, "Имя не может состоять из цифр!");
            }
            else if (textBoxNameRoomer.Text.Length < 3)
            {
                errorProviderRoomer.SetError(textBoxNameRoomer, "Слишком короткое имя!");
            }
            else
            {
                errorProviderRoomer.Clear();
            }
        }
        
        private void textBoxPatronymicRoomer_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(textBoxPatronymicRoomer.Text))
            {
                errorProviderRoomer.SetError(textBoxPatronymicRoomer, "Не указано отчество!");
            }
            else if (int.TryParse(textBoxPatronymicRoomer.Text, out int number))
            {
                errorProviderRoomer.SetError(textBoxPatronymicRoomer, "Отчество не может состоять из цифр!");
            }
            else if (textBoxPatronymicRoomer.Text.Length < 3)
            {
                errorProviderRoomer.SetError(textBoxPatronymicRoomer, "Слишком короткое отчество!");
            }
            else
            {
                errorProviderRoomer.Clear();
            }
        }

        private void textBoxSurnameRoomer_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(textBoxSurnameRoomer.Text))
            {
                errorProviderRoomer.SetError(textBoxSurnameRoomer, "Не указана фамилия!");
            }
            else if (int.TryParse(textBoxSurnameRoomer.Text, out int number))
            {
                errorProviderRoomer.SetError(textBoxSurnameRoomer, "Фамилия не может состоять из цифр!");
            }
            else if (textBoxSurnameRoomer.Text.Length < 3)
            {
                errorProviderRoomer.SetError(textBoxSurnameRoomer, "Слишком короткая фамилия!");
            }
            else
            {
                errorProviderRoomer.Clear();
            }
        }

        private void textBoxPassportRoomer_Validating(object sender, CancelEventArgs e)
        {
            string pattern = @"^[0-9]+$";

            if (String.IsNullOrEmpty(textBoxPassportRoomer.Text))
            {
                errorProviderRoomer.SetError(textBoxPassportRoomer, "Не указан пасспорт!");
            }
            else if (!Regex.IsMatch(textBoxPassportRoomer.Text, pattern, RegexOptions.IgnoreCase))
            {
                errorProviderRoomer.SetError(textBoxPassportRoomer, "Паспорт должен состоять из цифр!");
            }
            else if (textBoxPassportRoomer.Text.Length != 10)
            {
                errorProviderRoomer.SetError(textBoxPassportRoomer, "Пасопорт должен содержать 10 цифр!");
            }
            else
            {
                errorProviderRoomer.Clear();
            }
        }

        private void textBoxPhoneRoomer_Validating(object sender, CancelEventArgs e)
        {
            string pattern = @"^[0-9]+$";

            if (String.IsNullOrEmpty(textBoxPhoneRoomer.Text))
            {
                errorProviderRoomer.SetError(textBoxPhoneRoomer, "Не указан номер телефона!");
            }
            else if (!Regex.IsMatch(textBoxPhoneRoomer.Text, pattern, RegexOptions.IgnoreCase))
            {
                errorProviderRoomer.SetError(textBoxPhoneRoomer, "Номер телефона должен состоять из цифр!");
            }
            else if (textBoxPhoneRoomer.Text.Length != 11)
            {
                errorProviderRoomer.SetError(textBoxPhoneRoomer, "Номер телефона должен содержать 11 цифр!");
            }
            else
            {
                errorProviderRoomer.Clear();
            }
        }

        private void buttonAddRoomer_Click(object sender, EventArgs e)
        {

            var NewValueOfPassport = textBoxPassportRoomer.Text;
            var CountPassport = 0;
            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT COUNT(*) as CountPassport FROM ROOMER
                                            WHERE PASSPORT = @newValueOfPassport";

                    command.Parameters.Add("@newValueOfPassport", SqlDbType.NVarChar).Value = NewValueOfPassport;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CountPassport = (int)reader[0];
                        }
                    }
                    connection.Close();
                }
            }

            if (CountPassport != 0)
            {
                var CheckRoomerForm = CheckRoomer.GetInstance();
                //MessageBox.Show("Постоялец с указанным паспортом есть в базе!");
                return;
            }

            var NewValueOfPhone = textBoxPhoneRoomer.Text;
            var CountPhone = 0;
            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT COUNT(*) as CountPhone FROM ROOMER
                                            WHERE PHONE = @newValueOfPhone";

                    command.Parameters.Add("@newValueOfPhone", SqlDbType.NVarChar).Value = NewValueOfPhone;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CountPhone = (int)reader[0];
                        }
                    }
                    connection.Close();
                }
            }

            if (CountPhone != 0)
            {
                var CheckRoomerForm = CheckRoomer.GetInstance();
                //MessageBox.Show("Постоялец с указанным номером телефона есть в базе!");
                return;
            }

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"INSERT INTO ROOMER
                                            VALUES (@Surname, @Name, @Patronymic, @Passport, @Phone)";

                    command.Parameters.Add("@Surname", SqlDbType.NVarChar).Value = (textBoxSurnameRoomer.Text);
                    command.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (textBoxNameRoomer.Text);
                    command.Parameters.Add("@Patronymic", SqlDbType.NVarChar).Value = (textBoxPatronymicRoomer.Text);
                    command.Parameters.Add("@Passport", SqlDbType.NVarChar).Value = (textBoxPassportRoomer.Text);
                    command.Parameters.Add("@Phone", SqlDbType.NVarChar).Value = (textBoxPhoneRoomer.Text);

                    command.ExecuteNonQuery();

                    connection.Close();
                }
            }

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                var NewValueOfNumRoom = comboBoxNumRoom.Text;

                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"UPDATE ROOM
                                            SET CONDITION = 'Занят'
                                            FROM ROOM 
                                            WHERE NUM_ROOM = @num_room";

                    command.Parameters.Add("@num_room", SqlDbType.Int).Value = NewValueOfNumRoom;

                    command.ExecuteNonQuery();

                    connection.Close();
                }
            }

            MessageBox.Show("Новый постоялец добавлен!");
            this.Close();
        }
        
        private void Roomer_Load(object sender, EventArgs e)
        {
            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT NUM_ROOM FROM ROOM
                                            WHERE CONDITION = 'Свободен'";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                                comboBoxNumRoom.Items.Add(reader[0].ToString());
                        }
                    }
                    connection.Close();
                }
            }
        }
    }
}
