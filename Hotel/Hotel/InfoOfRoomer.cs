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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Hotel
{
    public partial class InfoOfRoomer : Form
    {
        private string sqlConnectionString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
        private static InfoOfRoomer instance;
        public InfoOfRoomer()
        {
            InitializeComponent();
            this.Show();
        }

        // Единождое открытие
        public static InfoOfRoomer GetInstance(Form parentContainer)
        {
            if (instance == null || instance.IsDisposed)
            {
                instance = new InfoOfRoomer();
                instance.MdiParent = parentContainer;
                instance.FormBorderStyle = FormBorderStyle.None;
                instance.Dock = DockStyle.Right;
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

        private void InfoOfRoomer_Load(object sender, EventArgs e)
        {
            var roomersList = new List<RoomerModel>();

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT * FROM ROOMER";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var newRoomer = new RoomerModel();
                            newRoomer.Id_Roomer = (int)reader[0];
                            newRoomer.Surname = reader[1].ToString();
                            newRoomer.Name = reader[2].ToString();
                            newRoomer.Patronymic = reader[3].ToString();
                            newRoomer.Passport = reader[4].ToString();
                            newRoomer.Phone = reader[5].ToString();

                            roomersList.Add(newRoomer);
                        }
                    }

                    connection.Close();
                }
            }
            RoomerDataGridView.DataSource = roomersList;
            RoomerDataGridView.Columns["Id_Roomer"].ReadOnly = true;
        }

        private void DeleteRoomerbutton_Click(object sender, EventArgs e)
        {
            var index = RoomerDataGridView.SelectedCells[0].RowIndex;
            var IdRoomerForDelete = RoomerDataGridView[0, index].Value;
            int Num_room = -1;

            var CountIdRoomer = 0;

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT COUNT(*) as CountIdRoomer FROM REG_JOURNAL
                                            WHERE ID_ROOMER = @idRoomerForDelete";

                    command.Parameters.Add("@idRoomerForDelete", SqlDbType.NVarChar).Value = IdRoomerForDelete;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CountIdRoomer = (int)reader[0];
                        }
                    }
                    connection.Close();
                }
            }

            if (CountIdRoomer == 0)
            {
                MessageBox.Show("Сначала внесите запись в регистрационный журнал!");
                return;
            }

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT NUM_ROOM FROM REG_JOURNAL
                                            WHERE ID_ROOMER = @idRoomerForDelete";

                    command.Parameters.Add("@idRoomerForDelete", SqlDbType.Int).Value = IdRoomerForDelete;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Num_room = (int)reader[0];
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
                    command.CommandText = @"UPDATE ROOM
                                            SET CONDITION = 'Свободен'
                                            FROM ROOM 
                                            WHERE NUM_ROOM = @num_room";

                    command.Parameters.Add("@num_room", SqlDbType.Int).Value = Num_room;

                    command.ExecuteNonQuery();

                    connection.Close();
                }
            }

            MessageBox.Show("Постоялец выселен, номер свободен!");
        }

        private void AddRoomerbutton_Click(object sender, EventArgs e)
        {
            var AddRoomerForm = Roomer.GetInstance();
        }

        private void UpdateRoomerbutton_Click(object sender, EventArgs e)
        {
            var Admin = Select_All_Roomer();
        }

        private List<RoomerModel> Select_All_Roomer()
        {
            var roomersList = new List<RoomerModel>();

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT * FROM ROOMER";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var newRoomer = new RoomerModel();
                            newRoomer.Id_Roomer = (int)reader[0];
                            newRoomer.Surname = reader[1].ToString();
                            newRoomer.Name = reader[2].ToString();
                            newRoomer.Patronymic = reader[3].ToString();
                            newRoomer.Passport = reader[4].ToString();
                            newRoomer.Phone = reader[5].ToString();

                            roomersList.Add(newRoomer);
                        }
                    }

                    connection.Close();
                }
            }
            RoomerDataGridView.DataSource = roomersList;
            RoomerDataGridView.Columns["Id_Roomer"].ReadOnly = true;
            return roomersList;
        }

        private void SearchRoomer_Click(object sender, EventArgs e)
        {
            var roomersList = new List<RoomerModel>();
            roomersList.Clear();

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT * FROM ROOMER
                                            WHERE (Id_Roomer LIKE '%' + @newValueString + '%'
                                            OR Surname LIKE '%' + @newValueString + '%'
                                            OR Name LIKE '%' + @newValueString + '%'
                                            OR Patronymic LIKE '%' + @newValueString + '%'
                                            OR Passport LIKE '%' + @newValueString + '%'
                                            OR Phone LIKE '%' + @newValueString + '%')"
                    ;

                    command.Parameters.Add("@newValueString", SqlDbType.NVarChar).Value = textBoxSearchRoomer.Text;
                    
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var newRoomer = new RoomerModel();
                            newRoomer.Id_Roomer = (int)reader[0];
                            newRoomer.Surname = reader[1].ToString();
                            newRoomer.Name = reader[2].ToString();
                            newRoomer.Patronymic = reader[3].ToString();
                            newRoomer.Passport = reader[4].ToString();
                            newRoomer.Phone = reader[5].ToString();

                            roomersList.Add(newRoomer);
                        }
                    }
                    connection.Close();
                }
            }
            RoomerDataGridView.DataSource = roomersList;
            RoomerDataGridView.Columns["Id_Roomer"].ReadOnly = true;
        }
    }
}
