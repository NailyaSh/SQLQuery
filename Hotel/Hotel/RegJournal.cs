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
using System.Text.RegularExpressions;

namespace Hotel
{
    public partial class RegJournal : Form
    {
        private string sqlConnectionString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
        public RegJournal()
        {
            InitializeComponent();
            this.Show();
            textBoxRegTime.Validating += textBoxRegTime_Validating;
            textBoxEntry.Validating += textBoxEntry_Validating;
            textBoxDeparture.Validating += textBoxDeparture_Validating;
        }

        private void textBoxRegTime_Validating(object sender, CancelEventArgs e)
        {
            string pattern = @"^([0-1]\d|2[0-3])(:[0-5]\d){2}$";
;
            if (String.IsNullOrEmpty(textBoxRegTime.Text))
            {
                errorProviderRegJournal.SetError(textBoxRegTime, "Не указано время регистрации!");
            }
            else if (!Regex.IsMatch(textBoxRegTime.Text, pattern, RegexOptions.IgnoreCase))
            {
                errorProviderRegJournal.SetError(textBoxRegTime, "Время введено не в формате hh:mm:ss!");
            }
            else
            {
                errorProviderRegJournal.Clear();
            }
        }

        private void textBoxEntry_Validating(object sender, CancelEventArgs e)
        {
            string pattern = @"^[0-9]{4}-(0[1-9]|1[012])-(0[1-9]|1[0-9]|2[0-9]|3[01])$";

            if (String.IsNullOrEmpty(textBoxEntry.Text))
            {
                errorProviderRegJournal.SetError(textBoxEntry, "Не указана дата въезда!");
            }
            else if (!Regex.IsMatch(textBoxEntry.Text, pattern, RegexOptions.IgnoreCase))
            {
                errorProviderRegJournal.SetError(textBoxEntry, "Дата введена не в формате yyyy-mm-dd!");
            }
            else
            {
                errorProviderRegJournal.Clear();
            }
        }

        private void textBoxDeparture_Validating(object sender, CancelEventArgs e)
        {
            string pattern = @"^[0-9]{4}-(0[1-9]|1[012])-(0[1-9]|1[0-9]|2[0-9]|3[01])$";

            if (String.IsNullOrEmpty(textBoxDeparture.Text))
            {
                errorProviderRegJournal.SetError(textBoxDeparture, "Не указана дата выезда!");
            }
            else if (!Regex.IsMatch(textBoxDeparture.Text, pattern, RegexOptions.IgnoreCase))
            {
                errorProviderRegJournal.SetError(textBoxDeparture, "Дата введена не в формате yyyy-mm-dd!");
            }
            else
            {
                errorProviderRegJournal.Clear();
            }

            if (Regex.IsMatch(textBoxDeparture.Text, pattern, RegexOptions.IgnoreCase))
            {
                string[] dateOne = textBoxEntry.Text.Split('-');
                string[] dateTwo = textBoxDeparture.Text.Split('-');
                if (int.Parse(dateOne[0]) > int.Parse(dateTwo[0]))
                {
                    errorProviderRegJournal.SetError(textBoxDeparture, "Год въезда не может быть больше года выезда!");
                }
                else if (dateOne[0] == dateTwo[0])
                {
                    if (int.Parse(dateOne[1]) > int.Parse(dateTwo[1]))
                    {
                        errorProviderRegJournal.SetError(textBoxDeparture, "Месяц въезда не может быть больше месяца выезда!");
                    }
                    else if (dateOne[1] == dateTwo[1])
                    {
                        if (int.Parse(dateOne[2]) >= int.Parse(dateTwo[2]))
                        {
                             errorProviderRegJournal.SetError(textBoxDeparture, "День въезда не может быть больше дня выезда!");
                        }
                    }
                }
            }
        }


        private void buttonAddRegJournal_Click(object sender, EventArgs e)
        {
            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"INSERT INTO REG_JOURNAL
                                            VALUES (@RegTime, @IdRoomer, @NumRoom, @Entry, @Departure)";

                    command.Parameters.Add("@RegTime", SqlDbType.NVarChar).Value = (textBoxRegTime.Text);
                    command.Parameters.Add("@IdRoomer", SqlDbType.Int).Value = Convert.ToInt32(comboBoxIdRoomer.Text);
                    command.Parameters.Add("@NumRoom", SqlDbType.Int).Value = Convert.ToInt32(comboBoxNumRoom.Text);
                    command.Parameters.Add("@Entry", SqlDbType.NVarChar).Value = (textBoxEntry.Text);
                    command.Parameters.Add("@Departure", SqlDbType.NVarChar).Value = (textBoxDeparture.Text);

                    command.ExecuteNonQuery();

                    connection.Close();
                }
            }

            MessageBox.Show("Новая запись добавлена!");
            this.Close();
        }

        private static RegJournal instance;
        public static RegJournal GetInstance()
        {
            if (instance == null || instance.IsDisposed)
            {
                instance = new RegJournal();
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

        private void RegJournal_Load(object sender, EventArgs e)
        {
            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT NUM_ROOM FROM ROOM
                                            WHERE CONDITION = 'Занят'";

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

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT ID_ROOMER FROM ROOMER";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            comboBoxIdRoomer.Items.Add(reader[0].ToString());
                        }
                    }
                    connection.Close();
                }
            }
        }
    }
}
