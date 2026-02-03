using PersonalProject_2026_C_.Properties;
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
    public partial class Login : Form
    {

        FileHandler fileHandler = new FileHandler();
        List<Employee> users;
        int loginAttempts = 0;

        public Login()
        {
            InitializeComponent();
            users = fileHandler.ReadUsers();
        }

        public Login(string name) : this()
        {
            empNameTxt.Text = name;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void empNameTxt_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void EmpPasswordtxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void ContinueBtn_Click(object sender, EventArgs e)
        {
            string name = empNameTxt.Text;
            string password = EmpPasswordtxt.Text;

            bool found = false;
            foreach (Employee emp in users)
            {
                if (emp.EmpName == name && emp.EmpPassword == password)
                {
                    found = true;
                    loginAttempts = 0;
                    MessageBox.Show("Welcome, " + name + "!");

                    Dashboard F3 = new Dashboard();
                    F3.Show();        
                    this.Hide();
                }
            }

                    if (!found)
                    {
                        loginAttempts++;
                        MessageBox.Show("Login failed. Attempt " + loginAttempts + "/3");

                if (loginAttempts >= 3)
                {
                    MessageBox.Show("Account locked. Contact admin.");
                    Application.Exit();
                }



            }
        }

        private void EmpNametxtbx_Click(object sender, EventArgs e) 
        {

        }
    }
}
