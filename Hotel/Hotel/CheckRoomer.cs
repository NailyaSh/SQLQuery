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
    public partial class CheckRoomer : Form
    {
        private string sqlConnectionString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
        private static CheckRoomer instance;
        public CheckRoomer()
        {
            InitializeComponent();
            this.Show();
        }

        public static CheckRoomer GetInstance()
        {
            if (instance == null || instance.IsDisposed)
            {
                instance = new CheckRoomer();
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

        private void buttonAddRoomer_Click(object sender, EventArgs e)
        {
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

            MessageBox.Show("Новый постоялец добавлен. Не забудьте добавить запись в регистрационный журнал!");
            this.Close();
        }

        private void CheckRoomer_Load(object sender, EventArgs e)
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
