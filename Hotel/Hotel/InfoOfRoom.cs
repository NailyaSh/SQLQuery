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

namespace Hotel
{
    public partial class InfoOfRoom : Form
    {
        private string sqlConnectionString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
        public InfoOfRoom()
        {
            InitializeComponent();
            this.Show();
            
        }

        // Единождое открытие
        private static InfoOfRoom instance;

        public static InfoOfRoom GetInstance(Form parentContainer)
        {
            if (instance == null || instance.IsDisposed)
            {
                instance = new InfoOfRoom();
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

        private void InfoOfRoom_Load(object sender, EventArgs e)
        {
            var roomsList = new List<RoomModel>();

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT * FROM ROOM";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var newRoom = new RoomModel();
                            newRoom.Num_Room = (int)reader[0];
                            newRoom.Type = reader[1].ToString();
                            newRoom.Bed = (int)reader[2];
                            newRoom.Cost = (int)reader[3];
                            newRoom.Condition = reader[4].ToString();
                            newRoom.Id_Key = (int)reader[5];

                            roomsList.Add(newRoom);
                        }
                    }
                }
            }
            RoomDataGridView.DataSource = roomsList;
            RoomDataGridView.Columns["Num_Room"].ReadOnly = true;
        }
    }
}
