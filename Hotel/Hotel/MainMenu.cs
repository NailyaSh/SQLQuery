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
    public partial class MainMenu : Form
    {
        InfoOfRoom roomForm = null;
        InfoOfRoomer roomerForm = null;
        InfoOfAdmin adminForm = null;
        InfoOfRegJournal regJournalForm = null;

        private string sqlConnectionString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;

        public MainMenu()
        {
            InitializeComponent();
        }

        private void TableOfRoomButton_Click(object sender, EventArgs e)
        {
            if (roomerForm != null)
            {
                roomerForm.Close();
            }
            if (adminForm != null)
            {
                adminForm.Close();
            }
            if (regJournalForm != null)
            {
                regJournalForm.Close();
            }
            
            var newForm = InfoOfRoom.GetInstance(this);
            roomForm = newForm;
        }

        private void TableOfRoomerButton_Click(object sender, EventArgs e)
        {
            if (roomForm != null)
            {
                roomForm.Close();
            }
            if (adminForm != null)
            {
                adminForm.Close();
            }
            if (regJournalForm != null)
            {
                regJournalForm.Close();
            }
            
            var newForm = InfoOfRoomer.GetInstance(this);
            roomerForm = newForm;
        }

        private void TableOfAdminButton_Click(object sender, EventArgs e)
        {
            if (roomForm != null)
            {
                roomForm.Close();
            }
            if (roomerForm != null)
            {
                roomerForm.Close();
            }
            if (regJournalForm != null)
            {
                regJournalForm.Close();
            }
            
            var newForm = InfoOfAdmin.GetInstance(this);
            adminForm = newForm;
        }

        private void TableOfRegJournalButton_Click(object sender, EventArgs e)
        {
            if (roomForm != null)
            {
                roomForm.Close();
            }
            if (roomerForm != null)
            {
                roomerForm.Close();
            }
            if (adminForm != null)
            {
                adminForm.Close();
            }

            var newForm = InfoOfRegJournal.GetInstance(this);
            regJournalForm = newForm;
        }

    }
}
