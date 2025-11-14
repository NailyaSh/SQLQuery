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
    public partial class InfoOfAdmin : Form
    {
        private string sqlConnectionString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
        public InfoOfAdmin()
        {
            InitializeComponent();
            this.Show();
        }

        // Единождое открытие
        private static InfoOfAdmin instance;

        public static InfoOfAdmin GetInstance(Form parentContainer)
        {
            if (instance == null || instance.IsDisposed)
            {
                instance = new InfoOfAdmin();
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

        private void InfoOfAdmin_Load(object sender, EventArgs e)
        {
            var adminsList = new List<AdminModel>();

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT * FROM ADMIN";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var newAdmin = new AdminModel();
                            newAdmin.Id_Admin = (int)reader[0];
                            newAdmin.Fio_Admin = reader[1].ToString();
                            newAdmin.Id_Journal = (int)reader[2];

                            adminsList.Add(newAdmin);
                        }
                    }
                }
            }
            AdminDataGridView.DataSource = adminsList;
            AdminDataGridView.Columns["Id_Admin"].ReadOnly = true;
        }

        private void DeleteAdminbutton_Click(object sender, EventArgs e)
        {
            var index = AdminDataGridView.SelectedCells[0].RowIndex;
            var IdAdminForDelete = AdminDataGridView[0, index].Value;

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"DELETE FROM ADMIN
                                            WHERE ID_ADMIN = @idAdminForDelete";

                    command.Parameters.Add("@idAdminForDelete", SqlDbType.Int).Value = IdAdminForDelete;

                    command.ExecuteNonQuery();
                    
                    connection.Close();
                }
            }

            MessageBox.Show("Сотрудник уволен!");
        }

        private void AddAdminbutton_Click(object sender, EventArgs e)
        {
            var AddAdminForm = Admin.GetInstance();
        }

        private void UpdateAdminbutton_Click(object sender, EventArgs e)
        {
            var Admin = Select_All_Admin();
        }

        private List<AdminModel> Select_All_Admin()
        {
            var adminsList = new List<AdminModel>();

            using (var connection = new SqlConnection(sqlConnectionString))
            {
                using (var command = new SqlCommand())
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = @"SELECT * FROM ADMIN";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var newAdmin = new AdminModel();
                            newAdmin.Id_Admin = (int)reader[0];
                            newAdmin.Fio_Admin = reader[1].ToString();
                            newAdmin.Id_Journal = (int)reader[2];

                            adminsList.Add(newAdmin);
                        }
                    }
                }
            }
            AdminDataGridView.DataSource = adminsList;
            AdminDataGridView.Columns["Id_Admin"].ReadOnly = true;
            return adminsList;
        }
    }
}
