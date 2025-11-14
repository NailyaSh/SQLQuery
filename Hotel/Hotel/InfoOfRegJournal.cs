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
    public partial class InfoOfRegJournal : Form
    {
        private string sqlConnectionString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
        public InfoOfRegJournal()
        {
            InitializeComponent();
            this.Show();
        }

        // Единождое открытие
        private static InfoOfRegJournal instance;

        public static InfoOfRegJournal GetInstance(Form parentContainer)
        {
            if (instance == null || instance.IsDisposed)
            {
                instance = new InfoOfRegJournal();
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

        private void InfoOfRegJournal_Load(object sender, EventArgs e)
        {
            var regJournalList = new List<RegJournalModel>();

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT * FROM REG_JOURNAL";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var newRegJournal = new RegJournalModel();
                            newRegJournal.Id_Journal = (int)reader[0];
                            newRegJournal.Reg_Time = reader[1].ToString();
                            newRegJournal.Id_Roomer = (int)reader[2];
                            newRegJournal.Num_Room = (int)reader[3];
                            newRegJournal.Entry = reader[4].ToString();
                            newRegJournal.Departure = reader[5].ToString();

                            regJournalList.Add(newRegJournal);
                        }
                    }

                    connection.Close();
                }
            }
            RegJournalDataGridView.DataSource = regJournalList;
            RegJournalDataGridView.Columns["Id_Journal"].ReadOnly = true;
        }

        private void AddRegJournalbutton_Click(object sender, EventArgs e)
        {
            var AddRegJournalForm = RegJournal.GetInstance();
        }

        private void UpdateRegJournalbutton_Click(object sender, EventArgs e)
        {
            var RegJournal = Select_All_RegJournal();
        }

        private List<RegJournalModel> Select_All_RegJournal()
        {
            var regJournalList = new List<RegJournalModel>();

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT * FROM REG_JOURNAL";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var newRegJournal = new RegJournalModel();
                            newRegJournal.Id_Journal = (int)reader[0];
                            newRegJournal.Reg_Time = reader[1].ToString();
                            newRegJournal.Id_Roomer = (int)reader[2];
                            newRegJournal.Num_Room = (int)reader[3];
                            newRegJournal.Entry = reader[4].ToString();
                            newRegJournal.Departure = reader[5].ToString();

                            regJournalList.Add(newRegJournal);
                        }
                    }

                    connection.Close();
                }
            }

            RegJournalDataGridView.DataSource = regJournalList;
            RegJournalDataGridView.Columns["Id_Journal"].ReadOnly = true;
            return regJournalList;
        }
    }
}
