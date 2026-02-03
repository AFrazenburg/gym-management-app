using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonalProject_2026_C_
{
    public partial class Dashboard : Form
    {
        DataHandler dh = new DataHandler();

        public Dashboard()
        {
            InitializeComponent();
        }

        private void regBtn_Click(object sender, EventArgs e)
        {
            Register F3 = new Register();
            F3.Show();        
            this.Hide();
        }

        private void logOutBtn_Click(object sender, EventArgs e)
        {
            Login F2 = new Login();
            F2.Show();        
            this.Hide();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            Delete F4 = new Delete();
            F4.Show();    
            this.Hide();
        }

        private void viewBtn_Click(object sender, EventArgs e)
        {
            ViewMemDGV.DataSource = dh.view();
        }
    }
}
